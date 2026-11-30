// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Green20220302.Models
{
    public class ImageAsyncModerationRequest : TeaModel {
        /// <summary>
        /// <para>The moderation services supported by Image Moderation Enhancement Edition. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>baselineCheck: General baseline check.</description></item>
        /// <item><description>baselineCheck_pro: General baseline check - Professional Edition.</description></item>
        /// <item><description>baselineCheck_cb: General baseline check - Overseas Edition.</description></item>
        /// <item><description>tonalityImprove: Content governance moderation.</description></item>
        /// <item><description>aigcCheck: AIGC image moderation.</description></item>
        /// <item><description>profilePhotoCheck: Profile photo moderation.</description></item>
        /// <item><description>advertisingCheck: Marketing material moderation.</description></item>
        /// <item><description>liveStreamCheck: Video or live stream snapshot moderation.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>baselineCheck</para>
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
