// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class CreateSourceModelRequest : TeaModel {
        /// <summary>
        /// <para>The language used to generate the model. Valid values: zh_cn (Simplified Chinese) and en_us (English). Default value: zh_cn. This setting is not saved. If you do not specify this parameter when regenerating the model, the value falls back to zh_cn.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh_cn</para>
        /// </summary>
        [NameInMap("language")]
        [Validation(Required=false)]
        public string Language { get; set; }

        /// <summary>
        /// <para>The list of Logstore names involved in the modeling task. If you omit this parameter or pass an empty array, all Logstores in the project are used for modeling.</para>
        /// </summary>
        [NameInMap("logstores")]
        [Validation(Required=false)]
        public List<string> Logstores { get; set; }

    }

}
