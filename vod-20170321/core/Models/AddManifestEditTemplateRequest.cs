// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Vod20170321.Models
{
    public class AddManifestEditTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The name of the track template group.</para>
        /// <list type="bullet">
        /// <item><description>Required.</description></item>
        /// <item><description>The name must be 1 to 128 characters in length and can contain Chinese characters, letters, digits, underscores (_), number signs (#), hyphens (-), and spaces.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>add-multilang-tracks</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>[{&quot;Name&quot;:&quot;video-hd&quot;,&quot;Type&quot;:&quot;Video&quot;,&quot;Container&quot;:{&quot;Format&quot;:&quot;m3u8&quot;},&quot;Video&quot;:{&quot;Codec&quot;:&quot;H.264&quot;,&quot;Bitrate&quot;:&quot;4000&quot;},&quot;Status&quot;:1}]</para>
        /// </summary>
        [NameInMap("Templates")]
        [Validation(Required=false)]
        public string Templates { get; set; }

    }

}
