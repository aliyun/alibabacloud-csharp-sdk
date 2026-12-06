// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class AppLoginFlow : TeaModel {
        /// <summary>
        /// <para>The expiration time of the logon flow, in ISO 8601 UTC format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-06T08:50:00Z</para>
        /// </summary>
        [NameInMap("ExpiresAt")]
        [Validation(Required=false)]
        public string ExpiresAt { get; set; }

        /// <summary>
        /// <para>The logon flow ID, which is passed back as FlowId in subsequent requests.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3ef1fb5b-ddcf-4050-b3e2-294cc8fa4538</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The allowed logon methods, with code supported in the initial version.</para>
        /// </summary>
        [NameInMap("Methods")]
        [Validation(Required=false)]
        public List<string> Methods { get; set; }

        /// <summary>
        /// <para>The steps that can be submitted for the current flow and their validation information. To continue the logon, select a value from <c>Steps</c> as <c>Step</c> and pass <c>Generation</c> as is to <c>ExpectedGeneration</c>. When the flow ends, <c>Steps</c> is empty.</para>
        /// </summary>
        [NameInMap("Next")]
        [Validation(Required=false)]
        public AppLoginFlowNext Next { get; set; }
        public class AppLoginFlowNext : TeaModel {
            /// <summary>
            /// <para>The expiration time of the verification code, in ISO 8601 UTC format. This is returned only during the challenge stage.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-06T08:45:00Z</para>
            /// </summary>
            [NameInMap("CodeExpiresAt")]
            [Validation(Required=false)]
            public string CodeExpiresAt { get; set; }

            /// <summary>
            /// <para>The current verification code generation, which is initially 0. Pass it as is to ExpectedGeneration when submitting the next step.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Generation")]
            [Validation(Required=false)]
            public int? Generation { get; set; }

            /// <summary>
            /// <para>The remaining seconds until a code can be resent. This is returned when a code-sending step already exists.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("ResendAfterSeconds")]
            [Validation(Required=false)]
            public int? ResendAfterSeconds { get; set; }

            /// <summary>
            /// <para>The submittable steps for the current stage. Resending still requires meeting the cooldown period. An empty array is returned in the terminal state.</para>
            /// </summary>
            [NameInMap("Steps")]
            [Validation(Required=false)]
            public List<string> Steps { get; set; }

        }

    }

}
