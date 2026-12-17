// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class ImportFpShotJobRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the DNA library. It is used to import text features in batches. A library can process only one import job in parallel. You can obtain the ID from the response parameters of <a href="https://help.aliyun.com/document_detail/170149.html">Submit a DNA library creation job</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>88c6ca184c0e47098a5b665e2a12****</para>
        /// </summary>
        [NameInMap("FpDBId")]
        [Validation(Required=false)]
        public string FpDBId { get; set; }

        /// <summary>
        /// <para>The import configuration. The value is a JSON object. Example: <c>{&quot;SaveType&quot;:&quot;onlysave&quot;}</c>. The <c>SaveType</c> field specifies the storage type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>save</b>: Deduplicates and imports data.</para>
        /// </description></item>
        /// <item><description><para><b>onlysave</b>: Imports data without deduplication.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;SaveType&quot;:&quot;onlysave&quot;}</para>
        /// </summary>
        [NameInMap("FpImportConfig")]
        [Validation(Required=false)]
        public string FpImportConfig { get; set; }

        /// <summary>
        /// <para>The OSS address of the import file. The value is a JSON object. Example: <c>{&quot;Bucket&quot;:&quot;example-bucket&quot;,&quot;Location&quot;:&quot;oss-cn-shanghai&quot;,&quot;Object&quot;:&quot;example.txt&quot;}</c>.</para>
        /// <remarks>
        /// <para>The region of the OSS bucket must be the same as the region where ApsaraVideo Media Processing (MPS) is deployed.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Bucket&quot;:&quot;example-bucket&quot;,&quot;Location&quot;:&quot;oss-cn-shanghai&quot;,&quot;Object&quot;:&quot;example.txt&quot;}</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string Input { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The ID of the MPS queue. You can obtain the ID from the <b>MPS console</b> &gt; <b>Global Settings</b> &gt; <b>MPS Queues</b> page. It is used to distinguish business and bind message notifications. If this parameter is not specified, the default MPS queue is used and no message notification is bound.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ae687c02fe944327ba9631e50da2****</para>
        /// </summary>
        [NameInMap("PipelineId")]
        [Validation(Required=false)]
        public string PipelineId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The custom user data. It supports Chinese characters, English letters, digits, and special characters. The maximum length is 128 bytes.</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
