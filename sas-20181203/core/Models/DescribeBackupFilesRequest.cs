// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeBackupFilesRequest : TeaModel {
        /// <summary>
        /// <para>The number of the page to return. Default value: <b>1</b>, which indicates that the first page is returned.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public string CurrentPage { get; set; }

        /// <summary>
        /// <para>The settings for the number of backup files to return on each page during paging in a paged query. Default value: <b>10</b>, which indicates that 10 backup files are returned on each page.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public string PageSize { get; set; }

        /// <summary>
        /// <para>The path of the backup policy file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>“”</para>
        /// </summary>
        [NameInMap("Path")]
        [Validation(Required=false)]
        public string Path { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The hash value of the backup file version.</para>
        /// <remarks>
        /// <para>You can first call the <a href="~~DescribeUserBackupMachines~~">DescribeUserBackupMachines</a> operation to obtain the server UUID, and then call the <a href="~~DescribeSnapshots~~">DescribeSnapshots</a> operation to query snapshots. You can obtain this parameter from the Snapshots[].SnapshotHash field in the response.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a7f26223ef3974c6fac324cd37713ab65ab618859d20b4039192a5da44d77b63</para>
        /// </summary>
        [NameInMap("SnapshotHash")]
        [Validation(Required=false)]
        public string SnapshotHash { get; set; }

        /// <summary>
        /// <para>The UUID of the server protected by the anti-ransomware policy.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeUserBackupMachines~~">DescribeUserBackupMachines</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6d5b361f-958d-48a8-a9d2-d6e82c1a****</para>
        /// </summary>
        [NameInMap("Uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
