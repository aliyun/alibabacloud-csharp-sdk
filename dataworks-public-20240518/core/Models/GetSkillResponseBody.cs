// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetSkillResponseBody : TeaModel {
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
        /// <para>The skill.</para>
        /// </summary>
        [NameInMap("Skill")]
        [Validation(Required=false)]
        public GetSkillResponseBodySkill Skill { get; set; }
        public class GetSkillResponseBodySkill : TeaModel {
            /// <summary>
            /// <para><b>The SKILL.md body.</b></para>
            /// 
            /// <b>Example:</b>
            /// <para>It takes three steps to put an elephant in a refrigerator: open the refrigerator door, put the elephant in, and close the refrigerator door</para>
            /// </summary>
            [NameInMap("Body")]
            [Validation(Required=false)]
            public string Body { get; set; }

            /// <summary>
            /// <para>The download URL for bundle.zip. This is a temporary URL that does not require authentication and expires after a certain period.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://your-bucket.oss-cn-hangzhou.aliyuncs.com/xxx.zip?Expires=...&Signature=">https://your-bucket.oss-cn-hangzhou.aliyuncs.com/xxx.zip?Expires=...&amp;Signature=</a>...</para>
            /// </summary>
            [NameInMap("BundleUrl")]
            [Validation(Required=false)]
            public string BundleUrl { get; set; }

            /// <summary>
            /// <para>The creator ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("CreatorId")]
            [Validation(Required=false)]
            public string CreatorId { get; set; }

            /// <summary>
            /// <para><b>The skill description.</b></para>
            /// 
            /// <b>Example:</b>
            /// <para>Data analysis skill</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The creation time. The value is a 13-digit millisecond UNIX timestamp returned as a string.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>1780555634000</para>
            /// </summary>
            [NameInMap("GmtCreateTime")]
            [Validation(Required=false)]
            public string GmtCreateTime { get; set; }

            /// <summary>
            /// <para>The last modification time. The value is a 13-digit millisecond UNIX timestamp returned as a string.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>1780555634000</para>
            /// </summary>
            [NameInMap("GmtModifiedTime")]
            [Validation(Required=false)]
            public string GmtModifiedTime { get; set; }

            /// <summary>
            /// <para>The last modifier ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("ModifierId")]
            [Validation(Required=false)]
            public string ModifierId { get; set; }

            /// <summary>
            /// <para><b>The skill name.</b></para>
            /// 
            /// <b>Example:</b>
            /// <para>my-skill</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The current publish pointer. This field is empty if the skill is not published. When querying a historical version, the version number is returned only if the version is still the current publish pointer. This does not mean that the historical version was never published.</para>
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
            /// <para>The integer definition version retrieved in this request. If no historical version is specified, this value is used as the ExpectedVersion for the next UpdateSkill call.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("SkillVersion")]
            [Validation(Required=false)]
            public int? SkillVersion { get; set; }

            /// <summary>
            /// <para>The status of the retrieved skill. To determine whether the current draft is consistent with the published version, check both SkillVersion and PublishedVersion.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PUBLISHED</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para><b>The visibility level.</b></para>
            /// 
            /// <b>Example:</b>
            /// <para>TENANT</para>
            /// </summary>
            [NameInMap("Visibility")]
            [Validation(Required=false)]
            public string Visibility { get; set; }

            /// <summary>
            /// <para><b>The visibility scope.</b></para>
            /// </summary>
            [NameInMap("VisibilityScope")]
            [Validation(Required=false)]
            public GetSkillResponseBodySkillVisibilityScope VisibilityScope { get; set; }
            public class GetSkillResponseBodySkillVisibilityScope : TeaModel {
                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>The list of visible project IDs.</b></para>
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
