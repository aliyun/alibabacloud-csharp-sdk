// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class SubmitStoryboardMaterialGenerateRequest : TeaModel {
        /// <summary>
        /// <para>The generation type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>generateType</para>
        /// </summary>
        [NameInMap("GenerateType")]
        [Validation(Required=false)]
        public string GenerateType { get; set; }

        /// <summary>
        /// <para>The list of target material IDs as a JSON array string. All IDs must exist in the materials[] array of the storyboard. Only materials with sourceType set to ai_generated and containing a description or prompt can be submitted. Materials of the asset type are rejected. The operation is idempotent for each object: materials that are already being generated are not submitted again.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;[&quot;mat_001&quot;,&quot;mat_002&quot;]&quot;</para>
        /// </summary>
        [NameInMap("MaterialIds")]
        [Validation(Required=false)]
        public string MaterialIds { get; set; }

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
