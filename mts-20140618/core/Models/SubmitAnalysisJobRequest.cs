// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class SubmitAnalysisJobRequest : TeaModel {
        /// <summary>
        /// <para>The configuration of the template analysis job. Set the parameters as needed. For more information, see <a href="https://help.aliyun.com/document_detail/29253.html">Parameter details</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;QualityControl&quot;:{&quot;RateQuality&quot;:25,&quot;MethodStreaming&quot;:&quot;network&quot;}}</para>
        /// </summary>
        [NameInMap("AnalysisConfig")]
        [Validation(Required=false)]
        public string AnalysisConfig { get; set; }

        /// <summary>
        /// <para>The job input, which is a JSON object. You must grant the read permissions on the bucket to ApsaraVideo Media Processing on the bucket authorization page in the OSS console. For more information, see <a href="https://help.aliyun.com/document_detail/29253.html">Parameter details</a>.</para>
        /// <remarks>
        /// <para>The region of the OSS bucket must be the same as the region of MPS.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Bucket&quot;:&quot;example-bucket&quot;,&quot;Location&quot;:&quot;oss-cn-hangzhou&quot;,&quot;Object&quot;:&quot;example.flv&quot;}</para>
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
        /// <para>The ID of the MPS queue. You can view the ID by choosing <b>MPS Console</b> &gt; <b>Global Settings</b> &gt; <b>Pipelines</b>. If asynchronous notification is required, make sure that an available message topic is bound to this MPS queue.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>bb558c1cc25b45309aab5be44d19****</para>
        /// </summary>
        [NameInMap("PipelineId")]
        [Validation(Required=false)]
        public string PipelineId { get; set; }

        /// <summary>
        /// <para>The transcoding priority of the job in its corresponding MPS queue.</para>
        /// <list type="bullet">
        /// <item><description>Valid values: <b>[1,10]</b>. A value of 10 indicates the highest priority.</description></item>
        /// <item><description>Default value: <b>6</b>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Priority")]
        [Validation(Required=false)]
        public string Priority { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The custom user data. It can contain Chinese and English characters, digits, and hyphens (-). It cannot start with a special character. The maximum length is 1,024 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testid-001</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
