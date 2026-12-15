// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomOutputDestination : TeaModel {
        /// <summary>
        /// <para>The ID of the managed Paimon catalog under the creator&quot;s account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>clg-paimon-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("catalogId")]
        [Validation(Required=false)]
        public string CatalogId { get; set; }

        /// <summary>
        /// <para>The name of the destination Paimon catalog under the creator&quot;s account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prod_paimon_catalog</para>
        /// </summary>
        [NameInMap("catalogName")]
        [Validation(Required=false)]
        public string CatalogName { get; set; }

        /// <summary>
        /// <para>The ID of the destination Paimon database.</para>
        /// 
        /// <b>Example:</b>
        /// <para>db-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("databaseId")]
        [Validation(Required=false)]
        public string DatabaseId { get; set; }

        /// <summary>
        /// <para>The name of the destination Paimon database, which is located in the creator&quot;s account and is not the system database.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cleanroom_outputs</para>
        /// </summary>
        [NameInMap("databaseName")]
        [Validation(Required=false)]
        public string DatabaseName { get; set; }

        /// <summary>
        /// <para>The output destination type. Valid values: TABLE.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TABLE</para>
        /// </summary>
        [NameInMap("destinationType")]
        [Validation(Required=false)]
        public string DestinationType { get; set; }

        /// <summary>
        /// <para>The result table format. The value is fixed to PAIMON.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PAIMON</para>
        /// </summary>
        [NameInMap("tableFormat")]
        [Validation(Required=false)]
        public string TableFormat { get; set; }

    }

}
