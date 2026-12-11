// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class GetSnapshotErrorFileDownloadLinkRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the backup client. Optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c-000***o48</para>
        /// </summary>
        [NameInMap("ClientId")]
        [Validation(Required=false)]
        public string ClientId { get; set; }

        /// <summary>
        /// <para>The file that records backup failure information, including information about partially completed backups. Set the value to the ErrorFile field returned by operations such as ListSnapshots. The value is typically the backup job ID with a .csv suffix. Temporary report files that start with temp/ are also supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>job-000***gb6_0.csv</para>
        /// </summary>
        [NameInMap("ErrorFile")]
        [Validation(Required=false)]
        public string ErrorFile { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> Do not specify this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Deprecated</para>
        /// </summary>
        [NameInMap("Token")]
        [Validation(Required=false)]
        public string Token { get; set; }

        /// <summary>
        /// <para>The ID of the backup vault. Optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v-000***jtz</para>
        /// </summary>
        [NameInMap("VaultId")]
        [Validation(Required=false)]
        public string VaultId { get; set; }

    }

}
