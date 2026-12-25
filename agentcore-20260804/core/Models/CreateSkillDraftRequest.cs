// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CreateSkillDraftRequest : TeaModel {
        /// <summary>
        /// <para>The request body.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public CreateSkillDraftRequestBody Body { get; set; }
        public class CreateSkillDraftRequestBody : TeaModel {
            /// <summary>
            /// <para>The version from which the draft is derived. If you leave this parameter empty, a new skill is created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.0.1</para>
            /// </summary>
            [NameInMap("basedOnVersion")]
            [Validation(Required=false)]
            public string BasedOnVersion { get; set; }

            /// <summary>
            /// <para>The commit message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Initial version</para>
            /// </summary>
            [NameInMap("commitMsg")]
            [Validation(Required=false)]
            public string CommitMsg { get; set; }

            /// <summary>
            /// <para>The display name of the skill. This parameter is optional. The name can be up to 128 Unicode characters in length and cannot contain line breaks or control characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Code Review Assistant</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The JSON string of the skill card, which contains the complete skill information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;name&quot;:&quot;customer-service-skill&quot;,&quot;description&quot;:&quot;...&quot;}</para>
            /// </summary>
            [NameInMap("skillCard")]
            [Validation(Required=false)]
            public string SkillCard { get; set; }

            /// <summary>
            /// <para>The skill name.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>customer-service-skill</para>
            /// </summary>
            [NameInMap("skillName")]
            [Validation(Required=false)]
            public string SkillName { get; set; }

            /// <summary>
            /// <para>The target version number of the draft. If you do not specify this parameter, the version number automatically increments.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.0.2</para>
            /// </summary>
            [NameInMap("targetVersion")]
            [Validation(Required=false)]
            public string TargetVersion { get; set; }

        }

    }

}
