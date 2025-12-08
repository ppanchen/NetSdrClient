using NetSdrClientApp.Messages;

namespace NetSdrClientAppTests
{
    public class NetSdrMessageHelperTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void GetControlItemMessageTest()
        {
            //Arrange
            var type = NetSdrMessageHelper.MsgTypes.Ack;
            var code = NetSdrMessageHelper.ControlItemCodes.ReceiverState;
            int parametersLength = 7500;

            //Act
            byte[] msg = NetSdrMessageHelper.GetControlItemMessage(type, code, new byte[parametersLength]);

            var headerBytes = msg.Take(2);
            var codeBytes = msg.Skip(2).Take(2);
            var parametersBytes = msg.Skip(4);

            var num = BitConverter.ToUInt16(headerBytes.ToArray());
            var actualType = (NetSdrMessageHelper.MsgTypes)(num >> 13);
            var actualLength = num - ((int)actualType << 13);
            var actualCode = BitConverter.ToInt16(codeBytes.ToArray());

            //Assert
            Assert.That(headerBytes.Count(), Is.EqualTo(2));
            Assert.That(msg.Length, Is.EqualTo(actualLength));
            Assert.That(type, Is.EqualTo(actualType));

            Assert.That(actualCode, Is.EqualTo((short)code));

            Assert.That(parametersBytes.Count(), Is.EqualTo(parametersLength));
        }

        [Test]
        public void GetDataItemMessageTest()
        {
            //Arrange
            var type = NetSdrMessageHelper.MsgTypes.DataItem2;
            int parametersLength = 7500;

            //Act
            byte[] msg = NetSdrMessageHelper.GetDataItemMessage(type, new byte[parametersLength]);

            var headerBytes = msg.Take(2);
            var parametersBytes = msg.Skip(2);

            var num = BitConverter.ToUInt16(headerBytes.ToArray());
            var actualType = (NetSdrMessageHelper.MsgTypes)(num >> 13);
            var actualLength = num - ((int)actualType << 13);

            //Assert
            Assert.That(headerBytes.Count(), Is.EqualTo(2));
            Assert.That(msg.Length, Is.EqualTo(actualLength));
            Assert.That(type, Is.EqualTo(actualType));

            Assert.That(parametersBytes.Count(), Is.EqualTo(parametersLength));
        }

        //TODO: add more NetSdrMessageHelper tests
            [Test]
    public void GetSamples_ParsesSignedIntegers()
    {
        byte[] body = { 0x01, 0x00, 0xFF, 0xFF }; 

        var result = NetSdrMessageHelper.GetSamples(16, body).ToArray();

        Assert.That(result.Length, Is.EqualTo(2));
        Assert.That(result[0], Is.EqualTo(1));
        Assert.That(result[1], Is.EqualTo(-1));
    }
}

    }

    [Test]
    public void TranslateMessage_DataItem_WorksCorrectly()
    {
        var raw = NetSdrMessageHelper.GetDataItemMessage(
            NetSdrMessageHelper.MsgTypes.DataItem1,
            new byte[] { 0x10, 0x20 });

        bool ok = NetSdrMessageHelper.TranslateMessage(
            raw, out var type, out var code, out var seq, out var body);

        Assert.IsTrue(ok);
        Assert.That(type, Is.EqualTo(NetSdrMessageHelper.MsgTypes.DataItem1));
        Assert.That(code, Is.EqualTo(NetSdrMessageHelper.ControlItemCodes.None));
        Assert.That(seq, Is.GreaterThanOrEqualTo(0)); 
        Assert.That(body.Length, Is.EqualTo(2));
    }
    [Test]
    public void TranslateMessage_ControlItem_WorksCorrectly()
    {
        var raw = NetSdrMessageHelper.GetControlItemMessage(
            NetSdrMessageHelper.MsgTypes.SetControlItem,
            NetSdrMessageHelper.ControlItemCodes.RFFilter,
            new byte[] { 0xAA });

        bool ok = NetSdrMessageHelper.TranslateMessage(
            raw, out var type, out var code, out var seq, out var body);

        Assert.IsTrue(ok);
        Assert.That(type, Is.EqualTo(NetSdrMessageHelper.MsgTypes.SetControlItem));
        Assert.That(code, Is.EqualTo(NetSdrMessageHelper.ControlItemCodes.RFFilter));
        Assert.That(body[0], Is.EqualTo(0xAA));
    }
using NetSdrClientApp.Messages;

namespace NetSdrClientAppTests;

public class NetSdrMessageHelperTests
{
    [Test]
    public void GetControlItemMessage_CreatesValidMessage()
    {
        var msg = NetSdrMessageHelper.GetControlItemMessage(
            NetSdrMessageHelper.MsgTypes.SetControlItem,
            NetSdrMessageHelper.ControlItemCodes.ReceiverFrequency,
            new byte[] { 0x01, 0x02 });

        Assert.That(msg.Length, Is.GreaterThan(4));
        Assert.That(msg[2], Is.EqualTo(0x20)); 
    }

}
