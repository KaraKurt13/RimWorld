using Assets.Scripts.Objects;
using Assets.Scripts.Terrain;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class TilemapHelper
{
    public static Engine Engine;

    public static IEnumerable<Chunk> GetRoomChunks()
    {
        yield return null;
    }

    #region Rooms
    public static IEnumerable<Tile> GetConnectedWalls(Tile tile)
    {
        var queue = new Queue<Tile>();
        var checkedTiles = new HashSet<Tile>();
        queue.Enqueue(tile);
        while (queue.Count > 0)
        {
            var tileToCheck = queue.Dequeue();
            var neighbours = tileToCheck.GetOrthogonalNeighbours()
                .Where(t => t.HasRoomBoundaryObject()
                && !checkedTiles.Contains(t)
                && !queue.Contains(t));

            checkedTiles.Add(tileToCheck);
            if (tileToCheck.HasRoomBoundaryObject()) yield return tileToCheck;

            foreach (var neighbour in neighbours)
            {
                queue.Enqueue(neighbour);
            }
        }
    }

    public static Room CreateRoomIfPossible(IEnumerable<Tile> wallTiles)
    {
        if (wallTiles.Count() < 8) return null;

        var possibleRoomChunks = GetSurroundedChunks(wallTiles.Select(t => t.Chunk).Distinct()).ToHashSet();

        var uncheckedTiles = possibleRoomChunks.SelectMany(c => c.Tiles).Except(wallTiles).ToHashSet();
        var undefinedTiles = new HashSet<Tile>();
        List<Room> rooms = new();

        while (uncheckedTiles.Count() > 0)
        {
            var tileToCheck = uncheckedTiles.First();
            var queue = new HashSet<Tile>() { tileToCheck };
            bool isRoom = true;

            while (queue.Count() > 0)
            {
                Tile currentTile = queue.First();
                queue.Remove(currentTile);
                var neighbours = currentTile.GetAllNeighbours();
                if (currentTile.RelatedRoom != null || neighbours.Any(n => !possibleRoomChunks.Contains(n.Chunk)))
                {
                    isRoom = false;
                }
                undefinedTiles.Add(currentTile);
                uncheckedTiles.Remove(currentTile);

                foreach (var neighbour in neighbours.Where(n => uncheckedTiles.Contains(n) && !queue.Contains(n)))
                {
                    queue.Add(neighbour);
                }
            }

            if (isRoom)
            {
                var room = CreateRoom(undefinedTiles.ToList());
                rooms.Add(room);
            }
            undefinedTiles.Clear();
        }

        return null;
    }

    public static Room CreateRoom(List<Tile> roomTiles)
    {
        var room = new Room();
        var walls = roomTiles.SelectMany(t => t.GetAllNeighbours().Where(n => n.HasRoomBoundaryObject())).Distinct();
        room.Engine = Engine;
        room.Tiles = roomTiles;
        room.Chunks = roomTiles.Union(walls).Select(t => t.Chunk)
            .Distinct()
            .ToList();
        room.InitTemperatureZone();
        foreach (var tile in room.Tiles)
        {
            if (tile.RelatedRoom != null)
            {
                tile.RelatedRoom.Tiles.Remove(tile);
            }
            tile.RelatedRoom = room;
        }
        Engine.Rooms.Add(room);
        return room;
    }

    public static Room MergeRooms(IEnumerable<Room> rooms)
    {
        var tiles = rooms.SelectMany(r => r.Tiles).Distinct().ToList();

        var roomsTemperature = rooms.Sum(r => r.TemperatureZone.CurrentTemperature) / rooms.Count();

        foreach (var room in rooms)
        {
            room.Destroy();
        }
        var newRoom = CreateRoom(tiles);
        newRoom.TemperatureZone.CurrentTemperature = roomsTemperature;
        return newRoom;
    }
    #endregion Rooms

    #region PowerNetwork
    public static IEnumerable<Wire> GetConnectedWires(Tile tile)
    {
        var queue = new Queue<Tile>();
        var checkedTiles = new HashSet<Tile>();
        queue.Enqueue(tile);
        while (queue.Count > 0)
        {
            var tileToCheck = queue.Dequeue();
            var neighbours = tileToCheck.GetOrthogonalNeighbours()
                .Where(t => t.Wire != null
                && !checkedTiles.Contains(t)
                && !queue.Contains(t));

            checkedTiles.Add(tileToCheck);
            if (tileToCheck.Wire != null) yield return tileToCheck.Wire;

            foreach (var neighbour in neighbours)
            {
                queue.Enqueue(neighbour);
            }
        }
    }

    public static PowerNetwork MergePowerNetworks(IEnumerable<PowerNetwork> powerNetworks)
    {
        var wires = powerNetworks.SelectMany(n => n.Wires).ToList();
        foreach (var network in powerNetworks) network.Destroy();
        return new PowerNetwork(Engine, wires);
    }

    public static void CheckPowerNetworkForSeparation(PowerNetwork powerNetwork)
    {
        if (powerNetwork == null) return;

        var wiresToCheck = new HashSet<Wire>(powerNetwork.Wires);
        var wireNetworks = new List<IEnumerable<Wire>>();
        while (wiresToCheck.Count != 0)
        {
            var wireToCheck = wiresToCheck.First();
            var possibleWireNetwork = GetConnectedWires(wireToCheck.Tiles.Single());
            wiresToCheck.ExceptWith(possibleWireNetwork);
            wireNetworks.Add(possibleWireNetwork);
        }

        if (wireNetworks.Count > 1)
        {
            foreach (var wireNetwork in wireNetworks)
            {
                new PowerNetwork(Engine, wireNetwork);
            }
            powerNetwork.Destroy();
        }    
    }
    
    #endregion PowerNetwork

    public static IEnumerable<Chunk> GetSurroundedChunks(IEnumerable<Chunk> boundaryChunks)
    {
        var totalChunks = boundaryChunks.ToHashSet();
        var uncheckedChunks = new HashSet<Chunk>(Engine.CurrentWorld.Chunks.Except(totalChunks));
        var undefinedChunks = new HashSet<Chunk>();

        while (uncheckedChunks.Count() > 0)
        {
            var chunkToCheck = uncheckedChunks.First();
            var queue = new HashSet<Chunk>
            {
                chunkToCheck
            };

            var isEnclosed = true;
            while (queue.Count() > 0)
            {
                Chunk currentChunk = queue.First();
                queue.Remove(currentChunk);
                if (currentChunk.IsBoundary)
                {
                    isEnclosed = false;
                }
                undefinedChunks.Add(currentChunk);
                uncheckedChunks.Remove(currentChunk);

                var neighbours = Engine.CurrentWorld.GetChunkNeighbours(currentChunk)
                    .Where(c => !undefinedChunks.Contains(c)
                    && !totalChunks.Contains(c)
                    && !queue.Contains(c));
                foreach (var neighbour in neighbours)
                {
                    queue.Add(neighbour);
                }
            }

            if (isEnclosed)
            {
                foreach (var chunk in undefinedChunks)
                {
                    totalChunks.Add(chunk);
                }
            }

            undefinedChunks.Clear();
        }

        return totalChunks;
    }

    public static IEnumerable<Tile> GetEnclosedTiles(Tile tile)
    {
        var queue = new HashSet<Tile>() { tile };
        var checkedTiles = new HashSet<Tile>();
        while (queue.Count > 0)
        {
            var enclosedTile = queue.First();
            queue.Remove(enclosedTile);
            checkedTiles.Add(enclosedTile);

            yield return enclosedTile;

            var neighbors = enclosedTile.GetAllNeighbours().Where(t => !t.HasRoomBoundaryObject()
            && !checkedTiles.Contains(t)
            && !queue.Contains(t));
            foreach (var neighbor in neighbors)
            {
                queue.Add(neighbor);
            }
        }
    }

    public static IEnumerable<Tile> GetOrientationTiles(ThingOrientation orientation, int x, int y, int width, int height)
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                switch (orientation)
                {
                    case ThingOrientation.E:
                        yield return Engine.CurrentWorld.GetTile(x + i, y + j);
                        break;
                    case ThingOrientation.N:
                        yield return Engine.CurrentWorld.GetTile(x - j, y + i);
                        break;
                    case ThingOrientation.W:
                        yield return Engine.CurrentWorld.GetTile(x - i, y - j);
                        break;
                    case ThingOrientation.S:
                        yield return Engine.CurrentWorld.GetTile(x + j, y - i);
                        break;
                }
            }
        }
    }

    public static Vector2 GetThingCenter(Tile tile, BuildingTypeEnum type, ThingOrientation orientation)
    {
        var thingType = DataLibrary.BuildingTypes[type];
        var tiles = GetOrientationTiles(orientation, tile.X, tile.Y, thingType.Width, thingType.Height);
        var thingCenter = new Vector2();
        foreach (var t in tiles)
        {
            thingCenter.x += t.Center.x;
            thingCenter.y += t.Center.y;
        }
        thingCenter = thingCenter / tiles.Count();
        return thingCenter;
    }

    public static Vector2 GetThingCenter(IEnumerable<Tile> tiles)
    {
        var thingCenter = new Vector2();
        foreach (var t in tiles)
        {
            thingCenter.x += t.Center.x;
            thingCenter.y += t.Center.y;
        }
        thingCenter = thingCenter / tiles.Count();
        return thingCenter;
    }
}
