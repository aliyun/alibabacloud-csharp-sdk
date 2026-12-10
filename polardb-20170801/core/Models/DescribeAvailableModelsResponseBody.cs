// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class DescribeAvailableModelsResponseBody : TeaModel {
        /// <summary>
        /// <para>The database engine.</para>
        /// 
        /// <b>Example:</b>
        /// <para>polardb_ai</para>
        /// </summary>
        [NameInMap("Engine")]
        [Validation(Required=false)]
        public string Engine { get; set; }

        /// <summary>
        /// <para>The DPI engine version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3.0</para>
        /// </summary>
        [NameInMap("EngineVersion")]
        [Validation(Required=false)]
        public string EngineVersion { get; set; }

        /// <summary>
        /// <para>The list of models.</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public List<DescribeAvailableModelsResponseBodyItems> Items { get; set; }
        public class DescribeAvailableModelsResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The registered foundation model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen3.6-plus</para>
            /// </summary>
            [NameInMap("BaseModelName")]
            [Validation(Required=false)]
            public string BaseModelName { get; set; }

            /// <summary>
            /// <para>The preview of the full startup command for the default deployment configuration of the model. After selecting the specification and engine, use the corresponding CommandPreview in DescribeModelClassList.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vllm serve /model/Qwen3-32B --tensor-parallel-size 4 --port 5000</para>
            /// </summary>
            [NameInMap("CommandPreview")]
            [Validation(Required=false)]
            public string CommandPreview { get; set; }

            /// <summary>
            /// <para>The container startup environment variables of the custom model registration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;HF_HOME&quot;:&quot;/cache/hf&quot;}</para>
            /// </summary>
            [NameInMap("ContainerEnv")]
            [Validation(Required=false)]
            public Dictionary<string, string> ContainerEnv { get; set; }

            /// <summary>
            /// <para>The source image address registered by the customer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>registry.example.com/customer/model:v1</para>
            /// </summary>
            [NameInMap("CustomImageSource")]
            [Validation(Required=false)]
            public string CustomImageSource { get; set; }

            /// <summary>
            /// <para>The registration key of the custom model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Qwen3-32B</para>
            /// </summary>
            [NameInMap("CustomModelName")]
            [Validation(Required=false)]
            public string CustomModelName { get; set; }

            /// <summary>
            /// <para>The name of the source OSS bucket.</para>
            /// 
            /// <b>Example:</b>
            /// <para>model-bucket</para>
            /// </summary>
            [NameInMap("CustomOssBucketName")]
            [Validation(Required=false)]
            public string CustomOssBucketName { get; set; }

            /// <summary>
            /// <para>The path in the source OSS bucket.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/models</para>
            /// </summary>
            [NameInMap("CustomOssBucketPath")]
            [Validation(Required=false)]
            public string CustomOssBucketPath { get; set; }

            /// <summary>
            /// <para>The deployment specification of the custom model registration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>polardb.gpu.gn8is.4xlarge</para>
            /// </summary>
            [NameInMap("DBInstanceClass")]
            [Validation(Required=false)]
            public string DBInstanceClass { get; set; }

            /// <summary>
            /// <para>The default input range code returned by the model catalog. Do not infer this value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>32k</para>
            /// </summary>
            [NameInMap("DefaultModelInputRange")]
            [Validation(Required=false)]
            public string DefaultModelInputRange { get; set; }

            /// <summary>
            /// <para>The direct startup command of the custom model registration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>python -m vllm.entrypoints.openai.api_server</para>
            /// </summary>
            [NameInMap("DirectCommand")]
            [Validation(Required=false)]
            public string DirectCommand { get; set; }

            /// <summary>
            /// <para>The display name of the model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>My Qwen3 32B</para>
            /// </summary>
            [NameInMap("DisplayModelName")]
            [Validation(Required=false)]
            public string DisplayModelName { get; set; }

            /// <summary>
            /// <para>The last modification time of the registration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-09-07 20:57:20</para>
            /// </summary>
            [NameInMap("GmtModified")]
            [Validation(Required=false)]
            public string GmtModified { get; set; }

            /// <summary>
            /// <para>The supported GPU card types.</para>
            /// </summary>
            [NameInMap("GpuRequired")]
            [Validation(Required=false)]
            public List<DescribeAvailableModelsResponseBodyItemsGpuRequired> GpuRequired { get; set; }
            public class DescribeAvailableModelsResponseBodyItemsGpuRequired : TeaModel {
                /// <summary>
                /// <para>The minimum number of GPU cards.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("GpuMinCount")]
                [Validation(Required=false)]
                public string GpuMinCount { get; set; }

                /// <summary>
                /// <para>The GPU card type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>NVIDIA A10</para>
                /// </summary>
                [NameInMap("GpuModel")]
                [Validation(Required=false)]
                public string GpuModel { get; set; }

            }

            /// <summary>
            /// <para>The image import status. Valid values: Importing, Available, and Failed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Available</para>
            /// </summary>
            [NameInMap("ImageImportStatus")]
            [Validation(Required=false)]
            public string ImageImportStatus { get; set; }

            /// <summary>
            /// <para>The image address of the model service registered by the customer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>registry.example.com/customer/model:v1</para>
            /// </summary>
            [NameInMap("ImageName")]
            [Validation(Required=false)]
            public string ImageName { get; set; }

            /// <summary>
            /// <para>The inference engine of the custom model registration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vllm</para>
            /// </summary>
            [NameInMap("InferenceEngine")]
            [Validation(Required=false)]
            public string InferenceEngine { get; set; }

            /// <summary>
            /// <para>The minimum CPU.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("MinimumCpu")]
            [Validation(Required=false)]
            public long? MinimumCpu { get; set; }

            /// <summary>
            /// <para>The minimum memory.</para>
            /// 
            /// <b>Example:</b>
            /// <para>16384</para>
            /// </summary>
            [NameInMap("MinimumMemory")]
            [Validation(Required=false)]
            public long? MinimumMemory { get; set; }

            /// <summary>
            /// <para>The registration ID of the custom model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("ModelId")]
            [Validation(Required=false)]
            public long? ModelId { get; set; }

            /// <summary>
            /// <para>The full list of input range codes returned by the model catalog.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;32k&quot;,&quot;128k&quot;]</para>
            /// </summary>
            [NameInMap("ModelInputRanges")]
            [Validation(Required=false)]
            public List<string> ModelInputRanges { get; set; }

            /// <summary>
            /// <para>The model name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Qwen3-32B-GPTQ-Int4</para>
            /// </summary>
            [NameInMap("ModelName")]
            [Validation(Required=false)]
            public string ModelName { get; set; }

            /// <summary>
            /// <para>The startup parameters of the custom model registration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;--max-model-len&quot;:&quot;32768&quot;}</para>
            /// </summary>
            [NameInMap("ModelParams")]
            [Validation(Required=false)]
            public Dictionary<string, string> ModelParams { get; set; }

            /// <summary>
            /// <para>The model series.</para>
            /// 
            /// <b>Example:</b>
            /// <para>BERT</para>
            /// </summary>
            [NameInMap("ModelSeries")]
            [Validation(Required=false)]
            public string ModelSeries { get; set; }

            /// <summary>
            /// <para>The model billing specification, which may differ from the deployed model name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen3-32b</para>
            /// </summary>
            [NameInMap("ModelSpec")]
            [Validation(Required=false)]
            public string ModelSpec { get; set; }

            /// <summary>
            /// <para>The model type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>custom</para>
            /// </summary>
            [NameInMap("ModelType")]
            [Validation(Required=false)]
            public string ModelType { get; set; }

            /// <summary>
            /// <para>The OSS path of the custom model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/my-model-bucket/models</para>
            /// </summary>
            [NameInMap("OssPath")]
            [Validation(Required=false)]
            public string OssPath { get; set; }

            /// <summary>
            /// <para>The ID of the AI cache instance for the PFS source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pfs-example</para>
            /// </summary>
            [NameInMap("PfsInstanceId")]
            [Validation(Required=false)]
            public string PfsInstanceId { get; set; }

            /// <summary>
            /// <para>The absolute weight directory for the PFS source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/weights/my-qwen</para>
            /// </summary>
            [NameInMap("PfsPath")]
            [Validation(Required=false)]
            public string PfsPath { get; set; }

            /// <summary>
            /// <para>The model name in the public weight directory.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen3.6-plus</para>
            /// </summary>
            [NameInMap("PublicWeightId")]
            [Validation(Required=false)]
            public string PublicWeightId { get; set; }

            /// <summary>
            /// <para>The registered storage region.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The registration version fingerprint of the model-level configuration. Pass this value as is to ExpectedRegistrationVersion when modifying the model-level configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dd606c9aabc677d318dcd242e17418bd</para>
            /// </summary>
            [NameInMap("RegistrationVersion")]
            [Validation(Required=false)]
            public string RegistrationVersion { get; set; }

            /// <summary>
            /// <para>The weight source. Valid values: oss, pfs, and public.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pfs</para>
            /// </summary>
            [NameInMap("Source")]
            [Validation(Required=false)]
            public string Source { get; set; }

            /// <summary>
            /// <para>The supported GPU models.</para>
            /// </summary>
            [NameInMap("SupportedGpuModels")]
            [Validation(Required=false)]
            public List<string> SupportedGpuModels { get; set; }

            /// <summary>
            /// <para>The model fine-tuning architecture.</para>
            /// 
            /// <b>Example:</b>
            /// <para>swift</para>
            /// </summary>
            [NameInMap("TuneArch")]
            [Validation(Required=false)]
            public string TuneArch { get; set; }

        }

        /// <summary>
        /// <para>The model type corresponding to the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>custom</para>
        /// </summary>
        [NameInMap("ModelType")]
        [Validation(Required=false)]
        public string ModelType { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3AA69096-757C-4647-B36C-29EBC2******</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The model fine-tuning architecture.</para>
        /// 
        /// <b>Example:</b>
        /// <para>swift</para>
        /// </summary>
        [NameInMap("TuneArch")]
        [Validation(Required=false)]
        public string TuneArch { get; set; }

    }

}
