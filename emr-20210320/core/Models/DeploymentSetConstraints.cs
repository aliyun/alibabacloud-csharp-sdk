// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class DeploymentSetConstraints : TeaModel {
        /// <summary>
        /// <para>The default value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CLUSTER</para>
        /// </summary>
        [NameInMap("DefaultValue")]
        [Validation(Required=false)]
        public string DefaultValue { get; set; }

        /// <summary>
        /// <para>Specifies whether the deployment set constraint policy is enabled. Valid values: ENABLED and DISABLED.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ENABLED</para>
        /// </summary>
        [NameInMap("EnableState")]
        [Validation(Required=false)]
        public string EnableState { get; set; }

        /// <summary>
        /// <para>The replacement strategy.</para>
        /// </summary>
        [NameInMap("ReplacementStrategy")]
        [Validation(Required=false)]
        public ReplacementStrategy ReplacementStrategy { get; set; }

        /// <summary>
        /// <para>The enumeration values.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;CLUSTER&quot;,&quot;NODE_GROUP&quot;,&quot;NONE&quot;]</para>
        /// </summary>
        [NameInMap("Values")]
        [Validation(Required=false)]
        public List<string> Values { get; set; }

    }

}
