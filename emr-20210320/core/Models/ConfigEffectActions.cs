// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ConfigEffectActions : TeaModel {
        /// <summary>
        /// <para>The configuration effective action.</para>
        /// 
        /// <b>Example:</b>
        /// <para>restart</para>
        /// </summary>
        [NameInMap("ConfigEffectAction")]
        [Validation(Required=false)]
        public string ConfigEffectAction { get; set; }

        /// <summary>
        /// <para>The effective configuration files.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;hdfs-site.xml&quot;]</para>
        /// </summary>
        [NameInMap("ConfigFiles")]
        [Validation(Required=false)]
        public List<string> ConfigFiles { get; set; }

    }

}
