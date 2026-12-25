// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class UpdateSkillResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>824F80BA-1778-5D8A-BAFF-668A4D9C4CC7</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The skill details.</para>
        /// </summary>
        [NameInMap("Skill")]
        [Validation(Required=false)]
        public UpdateSkillResponseBodySkill Skill { get; set; }
        public class UpdateSkillResponseBodySkill : TeaModel {
            /// <summary>
            /// <para>The body of SKILL.md.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Putting an elephant into a refrigerator involves three steps: open the refrigerator door, put the elephant in, and close the refrigerator door</para>
            /// </summary>
            [NameInMap("Body")]
            [Validation(Required=false)]
            public string Body { get; set; }

            /// <summary>
            /// <para>The ID of the creator.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("CreatorId")]
            [Validation(Required=false)]
            public string CreatorId { get; set; }

            /// <summary>
            /// <para>The description of the skill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Data analytics skill</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The creation time in milliseconds.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>1780555634000</para>
            /// </summary>
            [NameInMap("GmtCreateTime")]
            [Validation(Required=false)]
            public string GmtCreateTime { get; set; }

            /// <summary>
            /// <para>The last modification time in milliseconds.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>1780555634000</para>
            /// </summary>
            [NameInMap("GmtModifiedTime")]
            [Validation(Required=false)]
            public string GmtModifiedTime { get; set; }

            /// <summary>
            /// <para>The ID of the last modifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("ModifierId")]
            [Validation(Required=false)]
            public string ModifierId { get; set; }

            /// <summary>
            /// <para>The name of the skill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-skill</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The integer version pointed to by the current publish pointer. This parameter is empty if the skill has not been published. If PublishImmediately is set to true and the operation succeeds, this parameter points to the version saved in this request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("PublishedVersion")]
            [Validation(Required=false)]
            public int? PublishedVersion { get; set; }

            /// <summary>
            /// <para>The stable resource identifier of the skill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>skill_mj7a4p2x9k3q</para>
            /// </summary>
            [NameInMap("SkillId")]
            [Validation(Required=false)]
            public string SkillId { get; set; }

            /// <summary>
            /// <para>The integer definition version saved in this request. You can use it as ExpectedVersion for concurrency control in subsequent updates.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("SkillVersion")]
            [Validation(Required=false)]
            public int? SkillVersion { get; set; }

            /// <summary>
            /// <para>The current status of the skill. Saving a new draft does not automatically clear the existing publish pointer. Check both SkillVersion and PublishedVersion to determine the status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PUBLISHED</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The visibility level.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TENANT</para>
            /// </summary>
            [NameInMap("Visibility")]
            [Validation(Required=false)]
            public string Visibility { get; set; }

            /// <summary>
            /// <para>The visibility scope.</para>
            /// </summary>
            [NameInMap("VisibilityScope")]
            [Validation(Required=false)]
            public UpdateSkillResponseBodySkillVisibilityScope VisibilityScope { get; set; }
            public class UpdateSkillResponseBodySkillVisibilityScope : TeaModel {
                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para>The list of visible project IDs.</para>
                /// </summary>
                [NameInMap("ProjectIds")]
                [Validation(Required=false)]
                [Obsolete]
                public List<string> ProjectIds { get; set; }

                /// <summary>
                /// <para>The list of visible user IDs.</para>
                /// </summary>
                [NameInMap("UserIds")]
                [Validation(Required=false)]
                public List<string> UserIds { get; set; }

            }

        }

    }

}
