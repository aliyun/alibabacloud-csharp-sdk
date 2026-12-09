// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class OfflineSkillRequest : TeaModel {
        /// <summary>
        /// <para>The request body.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public OfflineSkillRequestBody Body { get; set; }
        public class OfflineSkillRequestBody : TeaModel {
            /// <summary>
            /// <para>Specifies whether to ignore associated agents and agent templates and forcibly take the skill offline.</para>
            /// </summary>
            [NameInMap("force")]
            [Validation(Required=false)]
            public bool? Force { get; set; }

            /// <summary>
            /// <para>The operation scope. Valid values: skill (the entire skill) and version (a specified version).</para>
            /// 
            /// <b>Example:</b>
            /// <para>version</para>
            /// </summary>
            [NameInMap("scope")]
            [Validation(Required=false)]
            public string Scope { get; set; }

            /// <summary>
            /// <para>The skill version number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.0.1</para>
            /// </summary>
            [NameInMap("skillVersion")]
            [Validation(Required=false)]
            public string SkillVersion { get; set; }

        }

    }

}
