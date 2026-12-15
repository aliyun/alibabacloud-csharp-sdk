// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class TemplateConfiguration : TeaModel {
        /// <summary>
        /// <para>The template annotations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;key&quot;: &quot;value&quot;
        ///   }</para>
        /// </summary>
        [NameInMap("aonotations")]
        [Validation(Required=false)]
        public Dictionary<string, object> Aonotations { get; set; }

        /// <summary>
        /// <para>The template ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sls.app.ack.ip.not_enough</para>
        /// </summary>
        [NameInMap("id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The template language.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn</para>
        /// </summary>
        [NameInMap("lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The tokens included in the template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;key&quot;: &quot;value&quot;
        ///   }</para>
        /// </summary>
        [NameInMap("tokens")]
        [Validation(Required=false)]
        public Dictionary<string, object> Tokens { get; set; }

        /// <summary>
        /// <para>The templatetype.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sys</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The template version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("version")]
        [Validation(Required=false)]
        public string Version { get; set; }

    }

}
