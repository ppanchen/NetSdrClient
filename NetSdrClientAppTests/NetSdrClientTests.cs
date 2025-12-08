using Moq;
using NetSdrClientApp;
using NetSdrClientApp.Networking;

namespace NetSdrClientAppTests;

public class NetSdrClientTests
{
    NetSdrClient _client;
    Mock<ITcpClient> _tcpMock;
    Mock<IUdpClient> _updMock;

    public NetSdrClientTests() { }

    [SetUp]
    public void Setup()
    {
        _tcpMock = new Mock<ITcpClient>();
        _tcpMock.Setup(tcp => tcp.Connect()).Callback(() =>
        {
            _tcpMock.Setup(tcp => tcp.Connected).Returns(true);
        });

        _tcpMock.Setup(tcp => tcp.Disconnect()).Callback(() =>
        {
            _tcpMock.Setup(tcp => tcp.Connected).Returns(false);
        });

        _tcpMock.Setup(tcp => tcp.SendMessageAsync(It.IsAny<byte[]>())).Callback<byte[]>((bytes) =>
        {
            _tcpMock.Raise(tcp => tcp.MessageReceived += null, _tcpMock.Object, bytes);
        });

        _updMock = new Mock<IUdpClient>();

        _client = new NetSdrClient(_tcpMock.Object, _updMock.Object);
    }

    [Test]
    public async Task ConnectAsyncTest()
    {
        //act
        await _client.ConnectAsync();

        //assert
        _tcpMock.Verify(tcp => tcp.Connect(), Times.Once);
        _tcpMock.Verify(tcp => tcp.SendMessageAsync(It.IsAny<byte[]>()), Times.Exactly(3));
    }

    [Test]
    public async Task DisconnectWithNoConnectionTest()
    {
        //act
        _client.Disconect();

        //assert
        //No exception thrown
        _tcpMock.Verify(tcp => tcp.Disconnect(), Times.Once);
    }

    [Test]
    public async Task DisconnectTest()
    {
        //Arrange 
        await ConnectAsyncTest();

        //act
        _client.Disconect();

        //assert
        //No exception thrown
        _tcpMock.Verify(tcp => tcp.Disconnect(), Times.Once);
    }

    [Test]
    public async Task StartIQNoConnectionTest()
    {

        //act
        await _client.StartIQAsync();

        //assert
        //No exception thrown
        _tcpMock.Verify(tcp => tcp.SendMessageAsync(It.IsAny<byte[]>()), Times.Never);
        _tcpMock.VerifyGet(tcp => tcp.Connected, Times.AtLeastOnce);
    }

    [Test]
    public async Task StartIQTest()
    {
        //Arrange 
        await ConnectAsyncTest();

        //act
        await _client.StartIQAsync();

        //assert
        //No exception thrown
        _updMock.Verify(udp => udp.StartListeningAsync(), Times.Once);
        Assert.That(_client.IQStarted, Is.True);
    }

    [Test]
    public async Task StopIQTest()
    {
        //Arrange 
        await ConnectAsyncTest();

        //act
        await _client.StopIQAsync();

        //assert
        //No exception thrown
        _updMock.Verify(tcp => tcp.StopListening(), Times.Once);
        Assert.That(_client.IQStarted, Is.False);
    }

    //TODO: cover the rest of the NetSdrClient code here
     [Test]
    public void GetControlItemMessage_CreatesValidMessage()
    {
        var msg = NetSdrMessageHelper.GetControlItemMessage(
            NetSdrMessageHelper.MsgTypes.SetControlItem,
            NetSdrMessageHelper.ControlItemCodes.ReceiverFrequency,
            new byte[] { 0x01, 0x02 });

        Assert.That(msg.Length, Is.GreaterThan(4));
        Assert.That(msg[2], Is.EqualTo(0x20)); // low byte of ReceiverFrequency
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
        Assert.That(seq, Is.GreaterThanOrEqualTo(0)); // some sequence number
        Assert.That(body.Length, Is.EqualTo(2));
    }

     [Test]
    public void GetSamples_ParsesSignedIntegers()
    {
        byte[] body = { 0x01, 0x00, 0xFF, 0xFF }; // 16-bit samples: 1 and -1

        var result = NetSdrMessageHelper.GetSamples(16, body).ToArray();

        Assert.That(result.Length, Is.EqualTo(2));
        Assert.That(result[0], Is.EqualTo(1));
        Assert.That(result[1], Is.EqualTo(-1));
    }
}
}
