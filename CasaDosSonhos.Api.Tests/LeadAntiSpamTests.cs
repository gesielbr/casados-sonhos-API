using CasaDosSonhos.Api.Validation;
using Xunit;

namespace CasaDosSonhos.Api.Tests;

public class LeadAntiSpamTests
{
    [Theory]
    [InlineData("+1 415 555 0132")]
    [InlineData("+1 416 555 0132")]
    [InlineData("+55 48 99999-9999")]
    [InlineData("(48) 99999-9999")]
    [InlineData("+33 6 12 34 56 78")]
    [InlineData("+86 138 0013 8000")]
    [InlineData("+49 30 901820")]
    [InlineData("+64 21 123 4567")]
    [InlineData("+353 87 123 4567")]
    [InlineData("+40 721 234 567")]
    public void TelefoneInternacionalValido(string telefone)
    {
        var attribute = new InternationalPhoneAttribute();

        Assert.True(attribute.IsValid(telefone));
    }

    [Theory]
    [InlineData("123456")]
    [InlineData("+1234567890123456")]
    [InlineData("telefone")]
    [InlineData("48+999999999")]
    [InlineData("-------")]
    [InlineData("+55 48 ABCD-9999")]
    public void TelefoneInvalido(string telefone)
    {
        var attribute = new InternationalPhoneAttribute();

        Assert.False(attribute.IsValid(telefone));
    }
}