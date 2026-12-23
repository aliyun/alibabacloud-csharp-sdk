// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Green20220302.Models
{
    public class ImageModerationRequest : TeaModel {
        /// <summary>
        /// <para>The detection types supported by Enhanced Image Moderation. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>postImageCheckByVL: image moderation service integrating large and small models</description></item>
        /// <item><description>postImageCheckByVL_cb: image moderation service integrating large and small models (Global Edition)</description></item>
        /// <item><description>adCheckByVL: ad traffic diversion detection service based on large models</description></item>
        /// <item><description>baselineCheckByVL: general-purpose image moderation large model service</description></item>
        /// <item><description>aigcDetectorFull: AI-generated image detection with implicit identifiers</description></item>
        /// <item><description>aigcDetector_ultra: AI-generated image detection (Ultimate Edition)</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>baselineCheck</para>
        /// </summary>
        [NameInMap("Service")]
        [Validation(Required=false)]
        public string Service { get; set; }

        /// <summary>
        /// <para>The parameter set for the content moderation object. The value is a JSON string.</para>
        /// <list type="bullet">
        /// <item><description>imageUrl: the URL of the object to be moderated. This parameter is required.</description></item>
        /// <item><description>dataId: the data ID of the object to be moderated. This parameter is optional.</description></item>
        /// <item><description>referer: the Referer request header, which is used in scenarios such as hotlink protection. This parameter is optional.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;imageUrl&quot;:&quot;<a href="https://img.alicdn.com/tfs/TB1U4r9AeH2gK0jSZJnXXaT1FXa-2880-480.png%22,%22dataId%22:%22img1234567%22%7D">https://img.alicdn.com/tfs/TB1U4r9AeH2gK0jSZJnXXaT1FXa-2880-480.png&quot;,&quot;dataId&quot;:&quot;img1234567&quot;}</a></para>
        /// </summary>
        [NameInMap("ServiceParameters")]
        [Validation(Required=false)]
        public string ServiceParameters { get; set; }

    }

}
