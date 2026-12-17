// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class SubmitMediaInfoJobRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to submit an asynchronous job. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: submits an asynchronous job. This value is recommended.</description></item>
        /// <item><description><b>false</b>: does not submit an asynchronous job.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Async")]
        [Validation(Required=false)]
        public bool? Async { get; set; }

        /// <summary>
        /// <para>The additional configuration for media information analysis, which is a JSON string. Currently, only the needMd5 field (Boolean) is supported. This field specifies whether to calculate and return the MD5 hash value of the input media file. This field takes effect only for asynchronous jobs (when Async is set to <b>true</b>). If this field is not configured, the MD5 hash value is not calculated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;needMd5&quot;:true}</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public string Config { get; set; }

        /// <summary>
        /// <para>The job input. For more information, see <a href="~~29253#section-f3p-d24-y2b~~">Input details</a>.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>In ApsaraVideo Media Processing API operations, the Object parameter must be <a href="https://help.aliyun.com/document_detail/423796.html">URL-encoded</a> based on UTF-8 before use.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>The region of the OSS bucket must be the same as the region where MPS is deployed.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Bucket&quot;:&quot;example-bucket&quot;,&quot;Location&quot;:&quot;example-location&quot;,&quot;Object&quot;:&quot;example%2Fexample.flv&quot;}</para>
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
        /// <para>The ID of the MPS queue. For more information, see <a href="https://help.aliyun.com/document_detail/29197.html">Terms</a>.</para>
        /// <list type="bullet">
        /// <item><description>Valid values: You can query and create MPS queues in the <a href="https://mps.console.aliyun.com/overview">MPS console</a> by choosing <b>Global Settings</b> &gt; <b>MPS Queues</b>.</description></item>
        /// <item><description>If you need asynchronous notifications, attach an MNS message to the MPS queue. For more information, see &lt;props=&quot;china&quot;&gt;<a href="https://help.aliyun.com/document_detail/42618.html">Accept message notifications</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/en/mps/receive-message-notifications/?spm=a2c63.p38356.0.0.b48576d2jxNSca">Accept message notifications</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>88c6ca184c0e432bbf5b665e2a15****</para>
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
        /// <para>The custom user data. It can contain letters, digits, and hyphens (-), and cannot start with a special character. The maximum length is 1,024 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testid-001</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
