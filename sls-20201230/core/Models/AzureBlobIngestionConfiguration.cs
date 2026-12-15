// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class AzureBlobIngestionConfiguration : TeaModel {
        /// <summary>
        /// <para>logstore</para>
        /// 
        /// <b>Example:</b>
        /// <para>myLogstore</para>
        /// </summary>
        [NameInMap("logstore")]
        [Validation(Required=false)]
        public string Logstore { get; set; }

        /// <summary>
        /// <para>The datasource config for the Azure Blob import node.</para>
        /// </summary>
        [NameInMap("source")]
        [Validation(Required=false)]
        public AzureBlobIngestionConfigurationSource Source { get; set; }

    }

}
