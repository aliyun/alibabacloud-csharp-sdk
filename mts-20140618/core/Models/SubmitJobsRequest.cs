// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class SubmitJobsRequest : TeaModel {
        /// <summary>
        /// <para>The job input. For more information, see <a href="https://help.aliyun.com/document_detail/29253.html">Input details</a>.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>In ApsaraVideo Media Processing (MPS) API operations, an object must be URL-encoded in UTF-8 before it is used.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>The region of the OSS bucket must be the same as the region where MPS is deployed.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Bucket&quot;:&quot;exampleBucket&quot;,&quot;Location&quot;:&quot;oss-cn-hangzhou&quot;,&quot;Object&quot;:&quot;example.flv&quot;,&quot;Referer&quot;: &quot;OSS anti-theft chain parameters set by the user in the OSS console&quot;}</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string Input { get; set; }

        /// <summary>
        /// <para>The OSS bucket where the output file is stored.</para>
        /// <list type="bullet">
        /// <item><description>The bucket must comply with OSS bucket definitions. For more information, see <a href="https://help.aliyun.com/document_detail/31827.html">Terms</a>.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>exampleBucket</para>
        /// </summary>
        [NameInMap("OutputBucket")]
        [Validation(Required=false)]
        public string OutputBucket { get; set; }

        /// <summary>
        /// <para>The region (OSS region) of the OSS bucket where the output file is stored.</para>
        /// <list type="bullet">
        /// <item><description>The OSS bucket must be in the same region as ApsaraVideo Media Processing.</description></item>
        /// <item><description>The bucket must comply with OSS bucket definitions. For more information, see <a href="https://help.aliyun.com/document_detail/31827.html">Terms</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>oss-cn-hangzhou</para>
        /// </summary>
        [NameInMap("OutputLocation")]
        [Validation(Required=false)]
        public string OutputLocation { get; set; }

        /// <summary>
        /// <para>The job output configurations. For more information, see <a href="https://help.aliyun.com/document_detail/29253.html">Output details</a>.</para>
        /// <list type="bullet">
        /// <item><description>Outputs is a JSON array of Output objects. The maximum size is 30.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;OutputObject&quot;:&quot;exampleOutput.mp4&quot;,&quot;TemplateId&quot;:&quot;6181666213ab41b9bc21da8ff5ff****&quot;,&quot;WaterMarks&quot;:[{&quot;InputFile&quot;:{&quot;Bucket&quot;:&quot;exampleBucket&quot;,&quot;Location&quot;:&quot;oss-cn-hangzhou&quot;,&quot;Object&quot;:&quot;image_01.png&quot;},&quot;WaterMarkTemplateId&quot;:&quot;9b772ce2740d4d55876d8b542d47****&quot;}],&quot;UserData&quot;:&quot;testid-001&quot;}]</para>
        /// </summary>
        [NameInMap("Outputs")]
        [Validation(Required=false)]
        public string Outputs { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The ApsaraVideo Media Processing (MPS) queue ID. For more information, see <a href="https://help.aliyun.com/document_detail/31827.html">Terms</a>.</para>
        /// <list type="bullet">
        /// <item><description><para>You can view the ID in the <a href="https://mps.console.aliyun.com/overview">MPS console</a> by choosing <b>Global Settings</b> &gt; <b>MPS queues and callbacks</b>.</para>
        /// </description></item>
        /// <item><description><para>If you need asynchronous notifications, attach a Message Service (MNS) message to the MPS queue. For more information, see &lt;props=&quot;china&quot;&gt;<a href="https://help.aliyun.com/document_detail/42618.html">Receive message notifications</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/apsaravideo-for-media-processing/latest/receive-message-notifications">Receive message notifications</a>.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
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

    }

}
