// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class UpdateStoryboardMaterialRequest : TeaModel {
        /// <summary>
        /// <para>The material information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;materialType&quot;:&quot;image&quot;,&quot;sourceType&quot;:&quot;asset&quot;,&quot;assetUrl&quot;:&quot;<a href="http://aiacs.idlbv65r.prod.xaliyun.com/probe2.png%5C%22%7D%5D">http://aiacs.idlbv65r.prod.xaliyun.com/probe2.png\&quot;}]</a></para>
        /// </summary>
        [NameInMap("Materials")]
        [Validation(Required=false)]
        public string Materials { get; set; }

        /// <summary>
        /// <para>The storyboard ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>xxx134xxx</para>
        /// </summary>
        [NameInMap("StoryboardId")]
        [Validation(Required=false)]
        public string StoryboardId { get; set; }

    }

}
