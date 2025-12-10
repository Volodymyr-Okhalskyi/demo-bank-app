using DemoBankApp.Extensions;
using DemoBankApp.Models;

namespace DemoBankApp;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    AccountModel person  = new AccountModel();
     

    [Test]
    public void TestPositiveWithTaxNumber()
    {
    person.TaxNumber = "1234";
    AssertBase.Equals(AccountExtensions.GetPersonalIdentifier(person),"1234");
    }

    [Test]
    public void TestPositiveWithoutTaxNumber()
    {
    person.TaxNumber = "";
    person.PassportSeries = "TT";
    person.PassportNumber = "123456";
    AssertBase.Equals(AccountExtensions.GetPersonalIdentifier(person),"TT123456");       
    }

    [Test]
    public void TestPositiveWithoutTaxNumberAndPassportSeries ()
    {
    person.TaxNumber = "";
    person.PassportSeries = "";
    person.PassportNumber = "123456";
    AssertBase.Equals(AccountExtensions.GetPersonalIdentifier(person),"123456");       
    }
}
