// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class MediaObject : TeaModel {
        /// <summary>
        /// <para>The file media asset.</para>
        /// <list type="bullet">
        /// <item><description>If Type is OSS, Media is a URL and supports the OSS and HTTP protocols.     </description></item>
        /// <item><description>If Type is Media, Media is a media asset ID.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://bucket.loction.aliyuncs.com/path/to/video.mp4">http://bucket.loction.aliyuncs.com/path/to/video.mp4</a></para>
        /// </summary>
        [NameInMap("Media")]
        [Validation(Required=false)]
        public string Media { get; set; }

        /// <summary>
        /// <para>The input type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>OSS: Alibaba Cloud OSS file </description></item>
        /// <item><description>Media: Media asset</description></item>
        /// <item><description>ExternalURL: External URL, not currently publicly supported</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OSS</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
