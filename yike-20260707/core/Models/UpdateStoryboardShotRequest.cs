// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class UpdateStoryboardShotRequest : TeaModel {
        /// <summary>
        /// <para>The new planned duration of the shot in seconds. The value must be an integer ranging from 3 to 30. This parameter is optional. If you do not specify this parameter, the original duration is retained. Modifying the script usually does not require changing the duration. <b>You must specify this parameter if the duration changes.</b> Non-numeric or out-of-range values are rejected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("DurationSeconds")]
        [Validation(Required=false)]
        public string DurationSeconds { get; set; }

        /// <summary>
        /// <para>The new natural language description of the shot. This parameter is required and must be 1 to 2,048 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Close-up: The product is squeezed onto the back of the hand, showcasing its refreshing texture</para>
        /// </summary>
        [NameInMap("ShotDesc")]
        [Validation(Required=false)]
        public string ShotDesc { get; set; }

        /// <summary>
        /// <para>The ID of the shot to be updated. The shot must already exist in the shots[] array of the storyboard. Otherwise, the request is rejected. You can obtain this ID from the shots[].shotId field returned by the GetStoryboard operation.</para>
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
