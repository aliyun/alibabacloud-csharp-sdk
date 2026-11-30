// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class UpdateAvatarTrainingJobRequest : TeaModel {
        /// <summary>
        /// <para>The description of the digital human. The description can be up to 1,000 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This is a digital human, intended for use in a certain scenario.</para>
        /// </summary>
        [NameInMap("AvatarDescription")]
        [Validation(Required=false)]
        public string AvatarDescription { get; set; }

        /// <summary>
        /// <para>The name of the digital human. The name can be up to 7 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The name of the digital human.</para>
        /// </summary>
        [NameInMap("AvatarName")]
        [Validation(Required=false)]
        public string AvatarName { get; set; }

        /// <summary>
        /// <para>The ID of the digital human training task.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>cdb3e74639973036bc84</b></b></para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>The media asset ID of the profile picture. The ID must be 32 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>571c704445f9a0ee011406c2</b></b></para>
        /// </summary>
        [NameInMap("Portrait")]
        [Validation(Required=false)]
        public string Portrait { get; set; }

        /// <summary>
        /// <para>The URL of the thumbnail.</para>
        /// <list type="bullet">
        /// <item><description>The thumbnail is uploaded to this URL after the training succeeds.</description></item>
        /// <item><description>The URL must be a valid public Object Storage Service (OSS) URL within your account.</description></item>
        /// <item><description>The URL can be up to 512 characters in length.</description></item>
        /// <item><description>The URL cannot be updated after the training succeeds.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://your-bucket.oss-cn-hangzhou.aliyuncs.com/thumbnail.png">https://your-bucket.oss-cn-hangzhou.aliyuncs.com/thumbnail.png</a></para>
        /// </summary>
        [NameInMap("Thumbnail")]
        [Validation(Required=false)]
        public string Thumbnail { get; set; }

        /// <summary>
        /// <para>Specifies whether the uploaded video supports a transparent channel.</para>
        /// <para>You can modify this parameter only for tasks in the Initialized or Training Failed state.
        /// <notice>Make sure that this setting matches the properties of the submitted training video. Otherwise, the synthesized digital human may behave abnormally.</notice></para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Transparent")]
        [Validation(Required=false)]
        public bool? Transparent { get; set; }

        /// <summary>
        /// <para>The media asset ID of the training video.</para>
        /// <list type="bullet">
        /// <item><description>The ID must be 32 characters in length.</description></item>
        /// <item><description>The MP4, MOV, and WebM formats are supported.</description></item>
        /// <item><description>The video duration must be between 5 and 15 minutes.</description></item>
        /// <item><description>The video resolution must be 1920 × 1080 or 1080 × 1920.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>571c704445f9a0ee011406c2</b></b></para>
        /// </summary>
        [NameInMap("Video")]
        [Validation(Required=false)]
        public string Video { get; set; }

    }

}
