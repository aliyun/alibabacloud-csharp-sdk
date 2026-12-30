// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Promotion20161220.Models
{
    public class FindLatestUserCodeRequest : TeaModel {
        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("aliuid")]
        [Validation(Required=false)]
        public long? Aliuid { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("definitionCode")]
        [Validation(Required=false)]
        public string DefinitionCode { get; set; }

    }

}
