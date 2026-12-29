// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class UpdateStoryboardShotRequest : TeaModel {
        /// <summary>
        /// <para>The new planned duration of the shot in integer seconds. Valid values: 3 to 30. This parameter is optional. If you do not specify this parameter, the original duration is retained, because updating the description usually does not require changing the duration. <b>If the duration changes, you must specify this parameter.</b> Non-numeric or out-of-range values are rejected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("DurationSeconds")]
        [Validation(Required=false)]
        public string DurationSeconds { get; set; }

        /// <summary>
        /// <para>The new natural language description of the shot. The description must be 2,048 characters or fewer and cannot be empty. This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Close-up: The product is squeezed onto the back of the hand, showcasing its refreshing texture</para>
        /// </summary>
        [NameInMap("ShotDesc")]
        [Validation(Required=false)]
        public string ShotDesc { get; set; }

        /// <summary>
        /// <para>The ID of the shot to update. The shot must already exist in the shots[] array of the storyboard. Otherwise, the request is rejected. You can obtain this ID from the shotId field in the shots[] array returned by GetStoryboard.</para>
        /// 
        /// <b>Example:</b>
        /// <para>shot_00x</para>
        /// </summary>
        [NameInMap("ShotId")]
        [Validation(Required=false)]
        public string ShotId { get; set; }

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
