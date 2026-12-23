// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UpdateSkillMetaRequest : TeaModel {
        /// <summary>
        /// <para>The request body.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public UpdateSkillMetaRequestBody Body { get; set; }
        public class UpdateSkillMetaRequestBody : TeaModel {
            /// <summary>
            /// <para>The display name of the skill. The name can be up to 128 Unicode characters in length and cannot contain line breaks or control characters. Pass an empty string to clear the display name. If you do not pass this parameter, the display name is not modified. You must provide at least one updatable field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Code Review Assistant</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

        }

    }

}
