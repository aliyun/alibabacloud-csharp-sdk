// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class EcIdAccountId : TeaModel {
        /// <summary>
        /// <para>The list of accessed accounts. An empty value indicates that all accounts under the current entity ID are selected.</para>
        /// </summary>
        [NameInMap("AccountIds")]
        [Validation(Required=false)]
        public List<long?> AccountIds { get; set; }

        /// <summary>
        /// <para>The enterprise entity ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1004064243473974</para>
        /// </summary>
        [NameInMap("EcId")]
        [Validation(Required=false)]
        public string EcId { get; set; }

    }

}
