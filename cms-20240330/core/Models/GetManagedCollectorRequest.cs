// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetManagedCollectorRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to return the effective native YAML configuration. If set to true, the collector.configYaml field is returned. Default value: false, which indicates that the configuration body is not returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("includeConfig")]
        [Validation(Required=false)]
        public bool? IncludeConfig { get; set; }

    }

}
