// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class BrowseFilesRequest : TeaModel {
        /// <summary>
        /// <para>The path of the directory. Use / to browse the root directory of the backup.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/data/</para>
        /// </summary>
        [NameInMap("AbsolutePath")]
        [Validation(Required=false)]
        public string AbsolutePath { get; set; }

        /// <summary>
        /// <para>The ID of the backup client.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c-000***o48</para>
        /// </summary>
        [NameInMap("ClientId")]
        [Validation(Required=false)]
        public string ClientId { get; set; }

        /// <summary>
        /// <para>The edition of Cloud Backup. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>STANDARD</b>: Standard Edition. This is the default value.</description></item>
        /// <item><description><b>BASIC</b>: Essential Edition. Only ECS File Backup Essential Edition is supported.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>STANDARD</para>
        /// </summary>
        [NameInMap("Edition")]
        [Validation(Required=false)]
        public string Edition { get; set; }

        /// <summary>
        /// <para>The number of results returned per query.</para>
        /// <para>Valid values: 10 to 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token used to retrieve the next page of results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJ***Q==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> Use the MaxResults and NextToken parameters for pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> Use the MaxResults and NextToken parameters for pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The hash value of the directory. If this parameter is not specified, the root directory of the backup is browsed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ef6***46a</para>
        /// </summary>
        [NameInMap("Path")]
        [Validation(Required=false)]
        public string Path { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b></para>
        /// 
        /// <b>Example:</b>
        /// <para>r-000***oy9</para>
        /// </summary>
        [NameInMap("RestoreId")]
        [Validation(Required=false)]
        public string RestoreId { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

        /// <summary>
        /// <para>The hash value of the backup point.</para>
        /// 
        /// <b>Example:</b>
        /// <para>971***e9d</para>
        /// </summary>
        [NameInMap("SnapshotHash")]
        [Validation(Required=false)]
        public string SnapshotHash { get; set; }

        /// <summary>
        /// <para>The storage class of the backup data. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>STANDARD</b>: Standard.</description></item>
        /// <item><description><b>ARCHIVE</b>: Archive.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>STANDARD</para>
        /// </summary>
        [NameInMap("StorageClass")]
        [Validation(Required=false)]
        public string StorageClass { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> Do not specify this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <hr>
        /// </summary>
        [NameInMap("Token")]
        [Validation(Required=false)]
        public string Token { get; set; }

        /// <summary>
        /// <para>The ID of the backup vault.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v-000***jtz</para>
        /// </summary>
        [NameInMap("VaultId")]
        [Validation(Required=false)]
        public string VaultId { get; set; }

    }

}
