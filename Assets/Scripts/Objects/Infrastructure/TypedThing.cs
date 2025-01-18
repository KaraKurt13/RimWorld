
namespace Assets.Scripts.Objects.Infrastructure
{
    public abstract class TypedThing : Thing
    {
        public virtual IThingType Type { get; set; }
    }

    public abstract class TypedThing<T> : TypedThing where T : IThingType
    {
        public T SpecificType { get; set; }

        public override IThingType Type => SpecificType;
    }
}