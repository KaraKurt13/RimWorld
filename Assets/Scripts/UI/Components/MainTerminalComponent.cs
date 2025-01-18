using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Properties;
using Assets.Scripts.UI;
using Assets.Scripts.UI.Subcomponents;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class MainTerminalComponent : ComponentBase
    {
        public InfoGraphSubcomponent InfoGraph;

        public GameObject MessagesSection, PowerSection, SignalsSection;

        private Building _terminal;

        private void Update()
        {
            if (PowerSection.activeSelf) UpdatePowerSection(); // replace with UpdatePowerSection
        }

        protected override void Draw()
        {
            _terminal = Engine.Player.InteractedThing as Building;
            InfoGraph.Draw();
        }

        protected override void Refresh()
        {
            
        }

        protected override void Undraw()
        {
            InfoGraph.Undraw();
            UndrawAllSections();
        }

        #region Messages
        public GameObject MessagePrefab;

        public Transform MessagesContainer;

        public MessageContextSubcomponent MessageContextSubcomponent;

        private TerminalMessageSubcomponent _openedMessage;

        public void DrawMessagesSection()
        {
            UndrawAllSections();
            DrawMessagesList();
            MessagesSection.SetActive(true);
        }

        private void UndrawMessagesSection()
        {
            MessageContextSubcomponent.Undraw();
            MessagesSection.SetActive(false);
            UnityHelper.DestroyAllChildren(MessagesContainer);

        }

        private void DrawMessagesList()
        {
            var terminalProperty = _terminal.Property as MainTerminal;
            foreach (var mes in terminalProperty.Messages)
            {
                var messageObject = Instantiate(MessagePrefab, MessagesContainer).GetComponent<TerminalMessageSubcomponent>();
                messageObject.Name.text = mes.Name;
                messageObject.RelatedMessage = mes;
                messageObject.Button.onClick.AddListener(() =>
                {
                    MessageContextSubcomponent.DrawMessage(messageObject);
                    mes.OnRead();
                }
                );
            }
        }
        #endregion Messages

        #region Power

        public Transform PowerGenerators, PowerConsumers, PowerContainers;

        public TextMeshProUGUI PowerGraph;

        public GameObject PowerDevicePrefab;

        private StringBuilder _builder = new();

        private List<(PowerDevicePrefab, PowerContainer)> _powerContainers = new();
        private List<(PowerDevicePrefab, IPowerConsumer)> _powerConsumers = new();
        private List<(PowerDevicePrefab, PowerGenerator)> _powerGenerators = new();

        public void DrawPowerSection()
        {
            UndrawAllSections();

            var network = _terminal.GetConnectedNetwork();
            if (network == null) Debug.Log("Network not found in Main terminal!");
            var powerConsumers = network.PowerConsumers;
            var powerGenerators = network.PowerGenerators;
            var powerContainers = network.PowerContainers;

            UpdatePowerGraph();
            foreach (var powerGenerator in powerGenerators)
            {
                var generator = Instantiate(PowerDevicePrefab, PowerGenerators).GetComponent<PowerDevicePrefab>();
                var building = powerGenerator.RelatedThing as Building;
                generator.Name.text = building.Type.Name;
                generator.AdditionalInfo.text = $"G: {powerGenerator.GetCurrentGenerationPerSecond():F1}W/s ";

                if (powerGenerator is IPowerControllable generatorControl) InitPowerToggle(generator.ToggleButton, generatorControl);
                else generator.ToggleButton.DisableBothButtons();
                _powerGenerators.Add((generator,powerGenerator));
            }

            foreach (var powerConsumer in powerConsumers)
            {
                var consumer = Instantiate(PowerDevicePrefab, PowerConsumers).GetComponent<PowerDevicePrefab>();
                var property = powerConsumer as Property;
                var building = property.RelatedThing as Building;
                consumer.Name.text = building.Type.Name;
                consumer.AdditionalInfo.text = $"G: {powerConsumer.RequiredPower:F1}W/s ";

                if (powerConsumer is IPowerControllable control) InitPowerToggle(consumer.ToggleButton, control);
                else consumer.ToggleButton.DisableBothButtons();
                _powerConsumers.Add((consumer, powerConsumer));
            }

            foreach (var powerContainer in powerContainers)
            {
                var container = Instantiate(PowerDevicePrefab, PowerContainers).GetComponent<PowerDevicePrefab>();
                var building = powerContainer.RelatedThing as Building;
                container.Name.text = building.Type.Name;
                container.AdditionalInfo.text = $"{powerContainer.CurrentCharge:F1}W / {powerContainer.MaxCapacity:F0}W";
                container.ToggleButton.DisableBothButtons();
                _powerContainers.Add((container, powerContainer));
            }

            PowerSection.SetActive(true);
        }

        private void InitPowerToggle(ToggleButton button, IPowerControllable control)
        {
            button.SetState(control.IsOn);
            button.On.onClick.AddListener(() =>
            {
                control.TurnOff();
                button.SetState(false);
            });

            button.Off.onClick.AddListener(() =>
            {
                control.TurnOn();
                button.SetState(true);
            });
        }

        private void UpdatePowerSection()
        {
            UpdatePowerGraph();
            foreach (var consumer in _powerConsumers)
            {
                var prefab = consumer.Item1;
                var consumerThing = consumer.Item2;
                var property = consumerThing as Property;
                var building = property.RelatedThing as Building;
                prefab.Name.text = building.Type.Name;
                prefab.AdditionalInfo.text = $"G: {consumerThing.RequiredPower}W/s ";
            }

            foreach (var generator in _powerGenerators)
            {
                var prefab = generator.Item1;
                var generatorThing = generator.Item2;
                var building = generatorThing.RelatedThing as Building;
                prefab.Name.text = building.Type.Name;
                prefab.AdditionalInfo.text = $"G: {generatorThing.GetCurrentGenerationPerSecond()}W/s ";
            }

            foreach (var container in _powerContainers)
            {
                var prefab = container.Item1;
                var containerThing = container.Item2;
                var building = containerThing.RelatedThing as Building;
                prefab.Name.text = building.Type.Name;
                prefab.AdditionalInfo.text = $"{containerThing.CurrentCharge:F0}W / {containerThing.MaxCapacity:F0}W";
            }
        }

        private void UpdatePowerGraph()
        {
            var network = _terminal.GetConnectedNetwork();
            _builder.Clear();
            _builder.AppendLine("Usage/Generation:");
            _builder.AppendLine($"{network.GetPowerUsagePerSecond():F1}W / {network.GetPowerGenerationPerSecond():F1}W");
            _builder.AppendLine();
            _builder.AppendLine("Total batteries capacity:");
            _builder.AppendLine($" {network.GetCurrentCharge():F0}W / {network.GetMaxCapacity():F0}W");
            PowerGraph.text = _builder.ToString();
        }

        public void UndrawPowerSection()
        {
            PowerSection.SetActive(false);
            _powerConsumers.Clear();
            _powerGenerators.Clear();
            _powerContainers.Clear();
            UnityHelper.DestroyAllChildren(PowerConsumers);
            UnityHelper.DestroyAllChildren(PowerGenerators);
            UnityHelper.DestroyAllChildren(PowerContainers);
        }

        #endregion Power

        #region Signals

        public void DrawSignalsSection()
        {
            UndrawAllSections();
            SignalsSection.SetActive(true);
        }

        public void UndrawSignalsSection()
        {
            SignalsSection.SetActive(false);
        }

        #endregion Signals

        private void UndrawAllSections()
        {
            UndrawMessagesSection();
            UndrawPowerSection();
            UndrawSignalsSection();
        }
    }
}