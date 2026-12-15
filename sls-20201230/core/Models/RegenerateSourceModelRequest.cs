// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class RegenerateSourceModelRequest : TeaModel {
        /// <summary>
        /// <para>The generation language. Valid values: zh_cn and en_us. Default value: zh_cn. This value is not inherited from the creation request and must be specified for each regeneration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh_cn</para>
        /// </summary>
        [NameInMap("language")]
        [Validation(Required=false)]
        public string Language { get; set; }

        /// <summary>
        /// <para>The list of Logstore names used for modeling. If this parameter is omitted or an empty array is specified, all Logstores in the project are used for modeling.</para>
        /// </summary>
        [NameInMap("logstores")]
        [Validation(Required=false)]
        public List<string> Logstores { get; set; }

    }

}
