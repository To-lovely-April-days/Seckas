 
using Sagian.TestingFramework;
using System;
using System.CodeDom;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Soap;

namespace Sagian.Serialization.Tests
{
  [TestOwner("JMP")]
  internal class SoapTests : TestSet
  {
    public void TestCaseInsensitive()
    {
      MemoryStream serializationStream = new MemoryStream();
      SoapFormatter soapFormatter = FormatterSetup.GetSoapFormatter();
      soapFormatter.Serialize((Stream) serializationStream, (object) new CaseSensitivity1());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      CaseSensitivity2 caseSensitivity2 = (CaseSensitivity2) soapFormatter.Deserialize((Stream) serializationStream);
      TestSet.Assert(caseSensitivity2.FAA == 12);
      TestSet.Assert(caseSensitivity2.foO == "blah");
    }

    public void TestDefaultsAndMappings()
    {
      MemoryStream serializationStream = new MemoryStream();
      SoapFormatter soapFormatter = FormatterSetup.GetSoapFormatter();
      soapFormatter.Serialize((Stream) serializationStream, (object) new TestDefFieldsAndMappingsOld1((INothing) new TestDefFieldsAndMappingsOld2()));
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestDefFieldsAndMappingsNew fieldsAndMappingsNew = (TestDefFieldsAndMappingsNew) soapFormatter.Deserialize((Stream) serializationStream);
      TestSet.Assert(fieldsAndMappingsNew.a == 5.0);
      TestSet.Assert(fieldsAndMappingsNew.b == 6);
      TestSet.Assert(fieldsAndMappingsNew.GetC() == "7");
      TestSet.Assert(fieldsAndMappingsNew.MyGuy == null);
      TestSet.Assert(fieldsAndMappingsNew.def == 42);
      TestSet.Assert(((TestDefFieldsAndMappingsNew) fieldsAndMappingsNew.OtherGuy).a == 5.0);
      TestSet.Assert(((TestDefFieldsAndMappingsNew) fieldsAndMappingsNew.OtherGuy).b == 6);
      TestSet.Assert(((TestDefFieldsAndMappingsNew) fieldsAndMappingsNew.OtherGuy).GetC() == "7");
      TestSet.Assert(((TestDefFieldsAndMappingsNew) fieldsAndMappingsNew.OtherGuy).MyGuy == null);
      TestSet.Assert(((TestDefFieldsAndMappingsNew) fieldsAndMappingsNew.OtherGuy).def == 42);
      TestSet.Assert(((TestDefFieldsAndMappingsNew) fieldsAndMappingsNew.OtherGuy).GotAnAlias == 12);
    }

    [TestException("Unable to deserialize a Sagian.Serialization.Tests.HaveFieldX object;  field x wasn't found in the data.", ExceptionType = typeof (SerializationException))]
    public void TestFailField()
    {
      MemoryStream serializationStream = new MemoryStream();
      SoapFormatter soapFormatter = FormatterSetup.GetSoapFormatter();
      soapFormatter.Serialize((Stream) serializationStream, (object) new NoFieldX());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      HaveFieldX haveFieldX = (HaveFieldX) soapFormatter.Deserialize((Stream) serializationStream);
    }

    [TestException("Unable to load field x in class Sagian.Serialization.Tests.HaveFieldX because the serialized data is of type HaveFieldX and the field is of type Int32.", ExceptionType = typeof (SerializationException))]
    public void TestFailFieldType()
    {
      MemoryStream serializationStream = new MemoryStream();
      SoapFormatter soapFormatter = FormatterSetup.GetSoapFormatter();
      soapFormatter.Serialize((Stream) serializationStream, (object) new HaveObjectFieldX());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      HaveFieldX haveFieldX = (HaveFieldX) soapFormatter.Deserialize((Stream) serializationStream);
    }

    [TestException("Unable to load field x in class Sagian.Serialization.Tests.HaveINothingFieldX because the serialized data is of type NothingUnsupported and the field is of type INothing.", ExceptionType = typeof (SerializationException))]
    public void TestFailFieldInterfaceType()
    {
      MemoryStream serializationStream = new MemoryStream();
      SoapFormatter soapFormatter = FormatterSetup.GetSoapFormatter();
      soapFormatter.Serialize((Stream) serializationStream, (object) new HaveINothingFieldX());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      HaveINothingFieldX haveInothingFieldX = (HaveINothingFieldX) soapFormatter.Deserialize((Stream) serializationStream);
    }

    [TestException("The type Sagian.Serialization.Tests.NonSerializable in Assembly Sagian", ExceptionType = typeof (SerializationException))]
    public void TestNotSerializableOnDeserialize()
    {
      MemoryStream serializationStream = new MemoryStream();
      SoapFormatter soapFormatter = FormatterSetup.GetSoapFormatter();
      soapFormatter.Serialize((Stream) serializationStream, (object) new Serializable());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      NonSerializable nonSerializable = (NonSerializable) soapFormatter.Deserialize((Stream) serializationStream);
    }

    [TestException("is not marked as serializable.", ExceptionType = typeof (SerializationException))]
    public void TestNotSerializableFieldOnDeserialize()
    {
      MemoryStream serializationStream = new MemoryStream();
      SoapFormatter soapFormatter = FormatterSetup.GetSoapFormatter();
      soapFormatter.Serialize((Stream) serializationStream, (object) new AlsoSerializable());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      AlsoSerializableMapped serializableMapped = (AlsoSerializableMapped) soapFormatter.Deserialize((Stream) serializationStream);
    }

    [Test]
    public void TestIndependent()
    {
      MemoryStream serializationStream = new MemoryStream();
      SoapFormatter soapFormatter = FormatterSetup.GetSoapFormatter();
      soapFormatter.Serialize((Stream) serializationStream, (object) new IndependentGuy());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((IndependentGuy) soapFormatter.Deserialize((Stream) serializationStream)).DontTouch == 15);
    }

    [TestException("Serialization of an object of type IndependentGuyFailSerialize failed: Ooops - I blew something up.")]
    public void TestIndependentFailSerialize()
    {
      MemoryStream serializationStream = new MemoryStream();
      FormatterSetup.GetSoapFormatter().Serialize((Stream) serializationStream, (object) new IndependentGuyFailSerialize());
    }

    [TestException("Deserialization of an object of type IndependentGuyFailDeserialize failed: Ooops - I blew something up.")]
    public void TestIndependentFailDeserialize()
    {
      MemoryStream serializationStream = new MemoryStream();
      SoapFormatter soapFormatter = FormatterSetup.GetSoapFormatter();
      soapFormatter.Serialize((Stream) serializationStream, (object) new IndependentGuyFailDeserialize());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      IndependentGuyFailDeserialize guyFailDeserialize = (IndependentGuyFailDeserialize) soapFormatter.Deserialize((Stream) serializationStream);
    }

    public void TestBadMappings()
    {
      MemoryStream serializationStream1 = new MemoryStream();
      SoapFormatter soapFormatter = FormatterSetup.GetSoapFormatter();
      soapFormatter.Serialize((Stream) serializationStream1, (object) new TestDefFieldsAndMappingsOld3(new TestDefFieldsAndMappingsOld3()));
      serializationStream1.Seek(0L, SeekOrigin.Begin);
      TestDefFieldsAndMappingsNew graph = (TestDefFieldsAndMappingsNew) soapFormatter.Deserialize((Stream) serializationStream1);
      TestSet.Assert(graph.UnusedFields.Contains((object) "DoesntExist"));
      MemoryStream serializationStream2 = new MemoryStream();
      soapFormatter.Serialize((Stream) serializationStream2, (object) graph);
      serializationStream2.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((TestDefFieldsAndMappingsNew) soapFormatter.Deserialize((Stream) serializationStream2)).UnusedFields.Contains((object) "DoesntExist"));
    }

    [Test]
    public void TestManyTypes()
    {
      MemoryStream serializationStream = new MemoryStream();
      SoapFormatter soapFormatter = FormatterSetup.GetSoapFormatter();
      soapFormatter.Serialize((Stream) serializationStream, (object) new HasManyTypes());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      HasManyTypes key = (HasManyTypes) soapFormatter.Deserialize((Stream) serializationStream);
      TestSet.Assert(key.en1 == MyEnum1.b);
      TestSet.Assert(key.en2 == MyEnum2.b);
      TestSet.Assert(key.x == 1);
      TestSet.Assert((double) key.y == 2.2000000476837158);
      TestSet.Assert(key.z == 3.3);
      TestSet.Assert(key.s == "foo");
      TestSet.Assert(key.c == 'a');
      TestSet.Assert(key.h != null);
      TestSet.Assert(key.l != null);
      TestSet.Assert(key.strings[0] == "a");
      TestSet.Assert(key.strings[1] == "b");
      TestSet.Assert(key.strings[2] == "c");
      TestSet.Assert((int) key.objs[0] == 1);
      TestSet.Assert((string) key.objs[1] == "a");
      TestSet.Assert(key.objs[2] is CodeCastExpression);
      TestSet.Assert(key.cobjs[0] is CodeComment && ((CodeComment) key.cobjs[0]).Text == "foo");
      TestSet.Assert(key.cobjs[1] is CodeArgumentReferenceExpression && ((CodeArgumentReferenceExpression) key.cobjs[1]).ParameterName == "foo");
      TestSet.Assert(key.r.ToString() == "dsfgdfg");
      TestSet.Assert(key.ba[0]);
      TestSet.Assert(key.ba[1]);
      TestSet.Assert(!key.ba[2]);
      TestSet.Assert(key.ba[3]);
      TestSet.Assert(key.xe.Message == "Foopy!");
      TestSet.Assert(key.xe.InnerException is SerializationException);
      TestSet.Assert(key.xe.InnerException.Message == "Ouch");
      TestSet.Assert(key.xe.InnerException.InnerException is ArgumentException);
      TestSet.Assert(((ArgumentException) key.xe.InnerException.InnerException).ParamName == "thing");
      TestSet.Assert(key.l[0] == key);
      TestSet.Assert(key.l[1] == key.l);
      TestSet.Assert(key.l[2] == key.h);
      TestSet.Assert(key.h[(object) key.l] == key);
      TestSet.Assert(key.h[(object) key.h] == key.l);
      TestSet.Assert(key.h[(object) key] == key.h);
    }

    [Test]
    public void VerifyFormatterCompatible()
    {
      Stream serializationStream1 = (Stream) new MemoryStream();
      FormatterSetup.GetSoapFormatter().Serialize(serializationStream1, (object) new SimpleObject());
      serializationStream1.Seek(0L, SeekOrigin.Begin);
      SimpleObject simpleObject1 = (SimpleObject) new SoapFormatter().Deserialize(serializationStream1);
      TestSet.Assert(simpleObject1.a == 1);
      TestSet.Assert(simpleObject1.b == 2);
      TestSet.Assert(simpleObject1.c == 3);
      Stream serializationStream2 = (Stream) new MemoryStream();
      new SoapFormatter().Serialize(serializationStream2, (object) new SimpleObject());
      serializationStream2.Seek(0L, SeekOrigin.Begin);
      SimpleObject simpleObject2 = (SimpleObject) FormatterSetup.GetSoapFormatter().Deserialize(serializationStream2);
      TestSet.Assert(simpleObject2.a == 1);
      TestSet.Assert(simpleObject2.b == 2);
      TestSet.Assert(simpleObject2.c == 3);
    }

    public void CheckInitFields()
    {
      SomeDefaults objectToInit1 = new SomeDefaults();
      TestSet.Assert(objectToInit1.TheAnswer == 0);
      TestSet.Assert(objectToInit1.TheQuestion == null);
      VersionableObjectSupport.InitializeFields((object) objectToInit1);
      TestSet.Assert(objectToInit1.TheAnswer == 42);
      TestSet.Assert(objectToInit1.TheQuestion == "Foo");
      NoDefaults objectToInit2 = new NoDefaults();
      TestSet.Assert(objectToInit2.TheAnswer == 0);
      TestSet.Assert(objectToInit2.TheQuestion == null);
      VersionableObjectSupport.InitializeFields((object) objectToInit2);
      TestSet.Assert(objectToInit2.TheAnswer == 0);
      TestSet.Assert(objectToInit2.TheQuestion == null);
    }

    [TestException("Unable to load field BadValue in class Sagian.Serialization.Tests.BadDefaults: Input string was not in a correct format.")]
    public void CheckFailInitFields() => VersionableObjectSupport.InitializeFields((object) new BadDefaults());

    public void TestCustomSaveAndLoad1()
    {
      Stream serializationStream = (Stream) new MemoryStream();
      SoapFormatter soapFormatter = FormatterSetup.GetSoapFormatter();
      soapFormatter.Serialize(serializationStream, (object) new CustomSaver());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((CustomSaver) soapFormatter.Deserialize(serializationStream)).foop == null);
    }

    public void TestCustomSaveAndLoad2()
    {
      Stream serializationStream = (Stream) new MemoryStream();
      SoapFormatter soapFormatter = FormatterSetup.GetSoapFormatter();
      soapFormatter.Serialize(serializationStream, (object) new CustomSaverLoader());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((CustomSaverLoader) soapFormatter.Deserialize(serializationStream)).foop != null);
    }

    public void TestCustomSaveAndLoad3()
    {
      Stream serializationStream = (Stream) new MemoryStream();
      SoapFormatter soapFormatter = FormatterSetup.GetSoapFormatter();
      soapFormatter.Serialize(serializationStream, (object) new CustomSaverLoader2());
      serializationStream.Seek(0L, SeekOrigin.Begin);
      TestSet.Assert(((CustomSaverLoader2) soapFormatter.Deserialize(serializationStream)).foop != null);
    }

    public void TestCustomSaveAndLoad4()
    {
      Stream serializationStream = (Stream) new MemoryStream();
      SoapFormatter soapFormatter = FormatterSetup.GetSoapFormatter();
      CustomSaverLoader3 graph = new CustomSaverLoader3();
      soapFormatter.Serialize(serializationStream, (object) graph);
      TestSet.Assert(graph.SawFoopSave);
      TestSet.Assert(graph.SawFoop2Save);
      TestSet.Assert(graph.SawFoop3Save);
      serializationStream.Seek(0L, SeekOrigin.Begin);
      CustomSaverLoader3 customSaverLoader3 = (CustomSaverLoader3) soapFormatter.Deserialize(serializationStream);
      TestSet.Assert(customSaverLoader3.SawFoopLoad);
      TestSet.Assert(customSaverLoader3.SawFoop2Load);
      TestSet.Assert(customSaverLoader3.SawFoop3Load);
    }

    [TestException("Serialization of an object of type CustomSaverLoaderFailSave failed: Unable to save field \"foop\": I failed to serialize.")]
    public void TestCustomSaveAndLoad5()
    {
      Stream serializationStream = (Stream) new MemoryStream();
      FormatterSetup.GetSoapFormatter().Serialize(serializationStream, (object) new CustomSaverLoaderFailSave());
    }
  }
}
