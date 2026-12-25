// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateSkillRequest : TeaModel {
        /// <summary>
        /// <para>The <b>download URL of bundle.zip</b> (HTTP or HTTPS). This parameter and SkillMdOverride are mutually exclusive.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example.com/skill.zip">https://example.com/skill.zip</a></para>
        /// </summary>
        [NameInMap("BundleUrl")]
        [Validation(Required=false)]
        public string BundleUrl { get; set; }

        /// <summary>
        /// <para>The <b>skill description</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Data analytics skill</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The extended metadata in key-value pairs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;appId&quot;:&quot;APP_CWJMV36CT9SAFW1QEHX7&quot;}</para>
        /// </summary>
        [NameInMap("Extra")]
        [Validation(Required=false)]
        public Dictionary<string, object> Extra { get; set; }

        /// <summary>
        /// <para>The <b>skill name</b>, which must be unique within the current account.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-skill</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>Specifies whether to publish the current skill version immediately after saving. If this parameter is omitted, set to null, or set to false, only a draft is saved. If this parameter is set to true, the existing publish validation is reused to publish the exact saved version. If the publication fails, the saved draft is retained and the original error is returned. Call GetSkill to read the data back before retrying.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("PublishImmediately")]
        [Validation(Required=false)]
        public bool? PublishImmediately { get; set; }

        /// <summary>
        /// <para>The body of SKILL.md. This parameter and BundleUrl are mutually exclusive. If you do not provide a bundle, use this field to create a lightweight skill that contains only SKILL.md.</para>
        /// 
        /// <b>Example:</b>
        /// <hr>
        /// <h2>name: example-skill
        /// description: Sample skill.</h2>
        /// <h1>Sample skill</h1>
        /// <para>Summarize the text provided by the user</para>
        /// </summary>
        [NameInMap("SkillMdOverride")]
        [Validation(Required=false)]
        public string SkillMdOverride { get; set; }

        /// <summary>
        /// <para>The <b>version note</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Initial version</para>
        /// </summary>
        [NameInMap("VersionNote")]
        [Validation(Required=false)]
        public string VersionNote { get; set; }

        /// <summary>
        /// <para>The <b>visibility level</b>. TENANT: visible to the tenant. PROJECT: visible to specified projects. USER: visible to specified users.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TENANT</para>
        /// </summary>
        [NameInMap("Visibility")]
        [Validation(Required=false)]
        public string Visibility { get; set; }

        /// <summary>
        /// <para>The visibility scope. The corresponding field is used based on the value of Visibility.</para>
        /// </summary>
        [NameInMap("VisibilityScope")]
        [Validation(Required=false)]
        public CreateSkillRequestVisibilityScope VisibilityScope { get; set; }
        public class CreateSkillRequestVisibilityScope : TeaModel {
            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para>The list of visible project IDs. This parameter takes effect when Visibility is set to PROJECT.</para>
            /// </summary>
            [NameInMap("ProjectIds")]
            [Validation(Required=false)]
            [Obsolete]
            public List<string> ProjectIds { get; set; }

            /// <summary>
            /// <para>The list of visible user IDs. This parameter takes effect when Visibility is set to USER.</para>
            /// </summary>
            [NameInMap("UserIds")]
            [Validation(Required=false)]
            public List<string> UserIds { get; set; }

        }

    }

}
