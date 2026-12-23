// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Green20220302.Models
{
    public class ImageAsyncModerationRequest : TeaModel {
        /// <summary>
        /// <para>The detection services supported by enhanced image detection. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>postImageCheckByVL: image moderation service that integrates large and small models</description></item>
        /// <item><description>postImageCheckByVL_cb: image moderation service that integrates large and small models (international edition)</description></item>
        /// <item><description>adCheckByVL: ad traffic diversion detection service based on large models</description></item>
        /// <item><description>baselineCheckByVL: general-purpose image moderation service based on large models</description></item>
        /// <item><description>aigcDetector_explain: AI-generated image detection service (explainable edition)</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>postImageCheckByVL</para>
        /// </summary>
        [NameInMap("Service")]
        [Validation(Required=false)]
        public string Service { get; set; }

        /// <summary>
        /// <para>The parameter set for the content moderation object in JSON character string format. When you specify imageUrl, the URL must be accessible from the Content Moderation backend via Direct Internet Access. Internal network URLs that require authentication, private links with access restrictions, or temporarily invalid URLs are not supported. Otherwise, a download error(imageUrl) fault is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;imageUrl&quot;:&quot;<a href="https://img.alicdn.com/tfs/TB1U4r9AeH2gK0jSZJnXXaT1FXa-2880-480.png%22,%22dataId%22:%22img123****%22%7D">https://img.alicdn.com/tfs/TB1U4r9AeH2gK0jSZJnXXaT1FXa-2880-480.png&quot;,&quot;dataId&quot;:&quot;img123****&quot;}</a></para>
        /// </summary>
        [NameInMap("ServiceParameters")]
        [Validation(Required=false)]
        public string ServiceParameters { get; set; }

    }

}
