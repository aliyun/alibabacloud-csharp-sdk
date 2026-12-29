// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class SubmitStoryboardShotGenerateRequest : TeaModel {
        /// <summary>
        /// <para>For short drama generation, an empty string or omission indicates parallel generation. The value serial indicates one-click continuous shot generation for all shots in the storyboard. This field can be omitted during fixing. If explicitly specified, it must match the mode of the source quality inspection task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>serial</para>
        /// </summary>
        [NameInMap("Mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The composite task parameters for short dramas, specified as a JSON object string. Set action=review to enable quality inspection, or action=fix to perform fixing. For fixing, the issues field is required. Each item must include a shotId and a non-empty array of problemId strings. You can use sourceJobId to specify the job ID of the source quality inspection. The requestToken can be used for deduplication of composite tasks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;action&quot;:&quot;review&quot;,&quot;requestToken&quot;:&quot;review-001&quot;}</para>
        /// </summary>
        [NameInMap("Params")]
        [Validation(Required=false)]
        public string Params { get; set; }

        /// <summary>
        /// <para>Required for parallel generation. Specify the IDs of the shots to be generated. All specified IDs must exist in the shots[] array of the storyboard. If any ID does not exist, the entire batch is rejected. Shots that are already being generated are directly included in the batch without duplicate submission. Omit this field for serial generation and fixing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;[&quot;shot_001&quot;,&quot;shot_002&quot;]&quot;</para>
        /// </summary>
        [NameInMap("ShotIds")]
        [Validation(Required=false)]
        public string ShotIds { get; set; }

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
