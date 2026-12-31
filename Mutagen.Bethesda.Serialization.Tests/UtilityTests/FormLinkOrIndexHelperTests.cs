using System.IO.Abstractions;
using Mutagen.Bethesda.Serialization.Newtonsoft;
using Mutagen.Bethesda.Serialization.Utility;
using Mutagen.Bethesda.Serialization.Yaml;
using Mutagen.Bethesda.Skyrim;
using Noggog;
using Noggog.Testing.AutoFixture;
using Shouldly;

namespace Mutagen.Bethesda.Serialization.SourceGenerator.Tests.UtilityTests;

public abstract class AFormLinkOrIndexHelperTests<TWriterKernal, TWriterObj, TReaderKernel, TReaderObj>
    : ASerializationTest<TWriterKernal, TWriterObj, TReaderKernel, TReaderObj>
    where TWriterKernal : ISerializationWriterKernel<TWriterObj>, new()
    where TReaderKernel : ISerializationReaderKernel<TReaderObj>, new()
{
    [Theory, DefaultAutoData]
    public void ZeroIndexRoundTrips(
        IFileSystem fileSystem,
        FilePath filePath)
    {
        var metaData = new SerializationMetaData(GameRelease.SkyrimSE);
        var condition = new GetInSameCellConditionData() { UseAliases = true };
        condition.Target.Index = 0;
        using (GetWriterObj(fileSystem, filePath, out var writer))
        {
            SerializationHelper.WriteFormLinkOrIndex(writer, "Target", condition.Target, metaData, WriterKernel);
        }

        var read = new GetInSameCellConditionData() { UseAliases = true };
        using (GetReaderObj(fileSystem, filePath, out var reader))
        {
            while (ReaderKernel.TryGetNextField(reader, out _))
            {
                SerializationHelper.ReadFormLinkOrIndex(reader, ReaderKernel, read.Target, metaData);
            }
        }
        read.Target.Index.ShouldBe(0u);
    }
}

public class JsonFormLinkOrIndexHelperTests : AFormLinkOrIndexHelperTests<
    NewtonsoftJsonSerializationWriterKernel, JsonWritingUnit,
    NewtonsoftJsonSerializationReaderKernel, JsonReadingUnit>
{
}

public class YamlFormLinkOrIndexHelperTests : AFormLinkOrIndexHelperTests<
    YamlSerializationWriterKernel, YamlWritingUnit,
    YamlSerializationReaderKernel, YamlReadingUnit>
{
}
