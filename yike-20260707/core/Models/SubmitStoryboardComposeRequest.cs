// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class SubmitStoryboardComposeRequest : TeaModel {
        /// <summary>
        /// <para>The composition parameters in JSON string format. This parameter is optional. Fields:</para>
        /// <list type="bullet">
        /// <item><description>subtitleParams (Object): The subtitle parameter object, which is passed through to the engine as-is.</description></item>
        /// <item><description>bgmUrl (String): The URL of the background music. The URL must start with http:// or https:// and be no more than 2,048 characters in length. Otherwise, the request is rejected.</description></item>
        /// <item><description>shotIds (Array): The array of shot IDs that participate in the composition and their sequence. By default, all completed shots are used. If this field is specified, each item must be a completed shot that has the status of completed and video artifacts generated. Otherwise, the request is rejected.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;{&quot;bgmUrl&quot;:&quot;<a href="https://example.com/bgm.mp3%5C%22,%5C%22shotIds%5C%22:%5B%5C%22shot_001%5C%22,%5C%22shot_002%5C%22%5D%7D">https://example.com/bgm.mp3\&quot;,\&quot;shotIds\&quot;:[\&quot;shot_001\&quot;,\&quot;shot_002\&quot;]}</a>&quot;</para>
        /// </summary>
        [NameInMap("ComposeParams")]
        [Validation(Required=false)]
        public string ComposeParams { get; set; }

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
