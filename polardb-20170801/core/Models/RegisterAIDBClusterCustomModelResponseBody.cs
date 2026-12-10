// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class RegisterAIDBClusterCustomModelResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether a new registration is created. A value of false indicates that an existing registration is updated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Created")]
        [Validation(Required=false)]
        public bool? Created { get; set; }

        /// <summary>
        /// <para>The display name and the initial name for client invocation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-qwen3</para>
        /// </summary>
        [NameInMap("DisplayModelName")]
        [Validation(Required=false)]
        public string DisplayModelName { get; set; }

        /// <summary>
        /// <para>The image import status. The initial value is Importing after registration with an image.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Importing</para>
        /// </summary>
        [NameInMap("ImageImportStatus")]
        [Validation(Required=false)]
        public string ImageImportStatus { get; set; }

        /// <summary>
        /// <para>The model registration ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("ModelId")]
        [Validation(Required=false)]
        public long? ModelId { get; set; }

        /// <summary>
        /// <para>The custom model registration key.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Qwen3-32B</para>
        /// </summary>
        [NameInMap("ModelName")]
        [Validation(Required=false)]
        public string ModelName { get; set; }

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
        /// <para>The normalized OSS path.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/my-model-bucket/models/qwen3</para>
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
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3AA6E0E4-1234-5678-90AB-1234567890AB</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The effective weight source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pfs</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

    }

}
