// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class SubmitSnapshotJobRequest : TeaModel {
        /// <summary>
        /// <para>The job input. For more information, see <a href="~~29253#section-f3p-d24-y2b~~">Input details</a>.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>In ApsaraVideo Media Processing API operations, the Object parameter must be <a href="https://help.aliyun.com/document_detail/423796.html">URL-encoded</a> based on UTF-8.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>The OSS region must be the same as the region where MPS resides.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Bucket&quot;:&quot;example-bucket&quot;,&quot;Location&quot;:&quot;example-location&quot;,&quot;Object&quot;:&quot;example%2Ftest.flv&quot;}</para>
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
        /// <para>The MPS queue ID. For more information, see <a href="https://help.aliyun.com/document_detail/29197.html">Terms</a>.</para>
        /// <list type="bullet">
        /// <item><description>Valid values: You can query and create MPS queues by choosing <b>Global Settings</b> &gt; <b>MPS queues</b> in the <a href="https://mps.console.aliyun.com/overview">MPS console</a>.</description></item>
        /// <item><description>If you require asynchronous notifications, attach an MNS message to the MPS queue. For more information, see &lt;props=&quot;china&quot;&gt;<a href="https://help.aliyun.com/document_detail/42618.html">accept message notifications</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/apsaravideo-for-media-processing/latest/receive-message-notifications">accept message notifications</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>dd3dae411e704030b921e52698e5****</para>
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
        /// <para>The snapshot configuration. For more information, see <a href="~~29253#section-zh2-324-y2b~~">SnapshotConfig parameters</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;OutputFile&quot;:{&quot;Bucket&quot;:&quot;example-001&quot;,&quot;Location&quot;:&quot;example-location&quot;,&quot;Object&quot;:&quot;{Count}.jpg&quot;},&quot;Time&quot;:&quot;5&quot;,&quot;Num&quot;:&quot;10&quot;,&quot;Interval&quot;:&quot;20&quot;}</para>
        /// </summary>
        [NameInMap("SnapshotConfig")]
        [Validation(Required=false)]
        public string SnapshotConfig { get; set; }

        /// <summary>
        /// <para>The custom user data. The value can contain Chinese and English characters, digits, and hyphens (-), and cannot start with a special character. The maximum length is 1,024 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testid-001</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
