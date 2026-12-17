// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class SubmitFpShotJobRequest : TeaModel {
        /// <summary>
        /// <para>The video fingerprinting configuration. It is a JSON object. For more information, see <a href="https://help.aliyun.com/document_detail/93568.html">FpShotConfig details</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///       &quot;PrimaryKey&quot;: &quot;12345****&quot;,
        ///       &quot;SaveType&quot;: &quot;save&quot;,
        ///       &quot;FpDBId&quot;: &quot;417f2ada5999daf****&quot;
        /// }</para>
        /// </summary>
        [NameInMap("FpShotConfig")]
        [Validation(Required=false)]
        public string FpShotConfig { get; set; }

        /// <summary>
        /// <para>The job input file URL. OSS URLs, HTTP URLs, and ApsaraVideo VOD media asset URLs are supported.</para>
        /// <list type="bullet">
        /// <item><description><para>OSS URL: an OSS triplet in JSON string format. Example: {&quot;Bucket&quot;:&quot;test-bucket&quot;,&quot;Location&quot;:&quot;oss-cn-shanghai&quot;,&quot;Object&quot;:&quot;test.mp4&quot;}.</para>
        /// </description></item>
        /// <item><description><para>HTTP URL: a publicly downloadable URL. Example: <a href="http://example-test-****.mp4">http://example-test-****.mp4</a>.</para>
        /// </description></item>
        /// <item><description><para>ApsaraVideo VOD media asset URL: a media asset ID in JSON string format. Example: {&quot;MediaId&quot;:&quot;99238***321&quot;}.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>The region of the OSS bucket and the storage region of the media asset must be the same as the region of ApsaraVideo Media Processing (MPS).</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Bucket&quot;:&quot;example-bucket-<b><b>&quot;,&quot;Location&quot;:&quot;oss-cn-shanghai&quot;,&quot;Object&quot;:&quot;example-</b></b>.flv&quot;}</para>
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
        /// <para>The ID of the MPS queue. It is used to bind message notifications. You can obtain the ID by choosing <b>ApsaraVideo Media Processing console</b> &gt; <b>Global Settings</b> &gt; <b>MPS Queues</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>88c6ca184c0e47098a5b665e2a12****</para>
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
        /// <para>The custom user data. The maximum length is 128 bytes. It cannot start with a special character.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testid-****</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
