// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class SubmitStoryboardScriptGenerateRequest : TeaModel {
        /// <summary>
        /// <para>The virtual avatar.</para>
        /// 
        /// <b>Example:</b>
        /// <para>17813820e2f7***301</para>
        /// </summary>
        [NameInMap("AvatarPortrait")]
        [Validation(Required=false)]
        public string AvatarPortrait { get; set; }

        /// <summary>
        /// <para>The target duration in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("DurationTargetSeconds")]
        [Validation(Required=false)]
        public string DurationTargetSeconds { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the avatar.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableAvatar")]
        [Validation(Required=false)]
        public string EnableAvatar { get; set; }

        /// <summary>
        /// <para>Specifies whether to overwrite the existing shots. Default value: false. If this parameter is set to false and the existing shots are not empty, the request is rejected. If this parameter is set to true, the generated script overwrites the existing shots.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("OverwriteShots")]
        [Validation(Required=false)]
        public bool? OverwriteShots { get; set; }

        /// <summary>
        /// <para>The script generation parameters in JSON string format. For the default policy, the fields include theme, sellingPoints (array of selling points), shotCount (expected number of shots), and styleOverride. If not specified, the storyboard metadata is used by default. For the broadcast policy, the fields include TextType (a value of 1 is rejected; v1 only supports the voiceover script semantics, which is 2), TextContent (voiceover script text or HTTP/HTTPS URL, up to 10,000 characters), SubjectAnchor, VisualComposition, and ShotlistSpec (whitelist: financial and creator-talk).</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;TextContent&quot;:&quot;Welcome to today&quot;s financial news briefing. xxx, that is all for today&quot;s financial news briefing. Thank you for watching.&quot;}</para>
        /// </summary>
        [NameInMap("ScriptParams")]
        [Validation(Required=false)]
        public string ScriptParams { get; set; }

        /// <summary>
        /// <para>The routing key for the script generation policy. If not specified, the default policy is used. Valid values: briefing-voiceover (news voiceover) and creator-talk (creator talk). Invalid values are rejected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>briefing-voiceover</para>
        /// </summary>
        [NameInMap("ScriptType")]
        [Validation(Required=false)]
        public string ScriptType { get; set; }

        /// <summary>
        /// <para>The storyboard ID returned by CreateStoryboard.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>xxx134xxx</para>
        /// </summary>
        [NameInMap("StoryboardId")]
        [Validation(Required=false)]
        public string StoryboardId { get; set; }

        /// <summary>
        /// <para>The text content entered by the user.</para>
        /// 
        /// <b>Example:</b>
        /// <para>script</para>
        /// </summary>
        [NameInMap("TextContent")]
        [Validation(Required=false)]
        public string TextContent { get; set; }

        /// <summary>
        /// <para>The text type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>query</para>
        /// </summary>
        [NameInMap("TextType")]
        [Validation(Required=false)]
        public string TextType { get; set; }

        /// <summary>
        /// <para>The user materials.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12312312***</para>
        /// </summary>
        [NameInMap("UserMaterials")]
        [Validation(Required=false)]
        public string UserMaterials { get; set; }

    }

}
