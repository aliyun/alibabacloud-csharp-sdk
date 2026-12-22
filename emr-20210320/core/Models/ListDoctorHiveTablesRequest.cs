// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ListDoctorHiveTablesRequest : TeaModel {
        /// <summary>
        /// <para>The cluster ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c-b933c5aac8fe****</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The date and time in ISO 8601 format. Example: 2023-01-01 represents January 1, 2023.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2023-01-01</para>
        /// </summary>
        [NameInMap("DateTime")]
        [Validation(Required=false)]
        public string DateTime { get; set; }

        /// <summary>
        /// <para>The maximum number of records to return in a single request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token that specifies the starting position for the next query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DD6B1B2A-5837-5237-ABE4-FF0C89568980</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The sort criterion. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>partitionNum: the number of partitions.</description></item>
        /// <item><description>totalFileCount: the total number of files.</description></item>
        /// <item><description>largeFileCount: the number of large files. A large file is larger than 1 GB in size.</description></item>
        /// <item><description>mediumFileCount: the number of medium files. A medium file is 128 MB to 1 GB in size.</description></item>
        /// <item><description>smallFileCount: the number of small files. A small file is 10 MB to 128 MB in size.</description></item>
        /// <item><description>tinyFileCount: the number of tiny files. A tiny file is larger than 0 MB and smaller than 10 MB in size.</description></item>
        /// <item><description>emptyFileCount: the number of empty files. An empty file is 0 MB in size.</description></item>
        /// <item><description>largeFileRatio: the proportion of large files. A large file is larger than 1 GB in size.</description></item>
        /// <item><description>mediumFileRatio: the proportion of medium files. A medium file is 128 MB to 1 GB in size.</description></item>
        /// <item><description>smallFileRatio: the proportion of small files. A small file is 10 MB to 128 MB in size.</description></item>
        /// <item><description>tinyFileRatio: the proportion of tiny files. A tiny file is larger than 0 MB and smaller than 10 MB in size.</description></item>
        /// <item><description>emptyFileRatio: the proportion of empty files. An empty file is 0 MB in size.</description></item>
        /// <item><description>hotDataSize: the size of hot data. Hot data refers to data accessed within the last 7 days.</description></item>
        /// <item><description>warmDataSize: the size of warm data. Warm data refers to data not accessed within the last 7 days but accessed within the last 30 days.</description></item>
        /// <item><description>coldDataSize: the size of cold data. Cold data refers to data not accessed within the last 30 days but accessed within the last 90 days.</description></item>
        /// <item><description>freezeDataSize: the size of frozen data. Frozen data refers to data not accessed within the last 90 days.</description></item>
        /// <item><description>totalDataSize: the total data size.</description></item>
        /// <item><description>hotDataRatio: the proportion of hot data. Hot data refers to data accessed within the last 7 days.</description></item>
        /// <item><description>warmDataRatio: the proportion of warm data. Warm data refers to data not accessed within the last 7 days but accessed within the last 30 days.</description></item>
        /// <item><description>coldDataRatio: the proportion of cold data. Cold data refers to data not accessed within the last 30 days but accessed within the last 90 days.</description></item>
        /// <item><description>freezeDataRatio: the proportion of frozen data. Frozen data refers to data not accessed within the last 90 days.</description></item>
        /// <item><description>totalFileDayGrowthCount: the daily increment of the total number of files.</description></item>
        /// <item><description>largeFileDayGrowthCount: the daily increment of the number of large files. A large file is larger than 1 GB in size.</description></item>
        /// <item><description>mediumFileDayGrowthCount: the daily increment of the number of medium files. A medium file is 128 MB to 1 GB in size.</description></item>
        /// <item><description>smallFileDayGrowthCount: the daily increment of the number of small files. A small file is 10 MB to 128 MB in size.</description></item>
        /// <item><description>tinyFileDayGrowthCount: the daily increment of the number of tiny files. A tiny file is larger than 0 MB and smaller than 10 MB in size.</description></item>
        /// <item><description>emptyFileDayGrowthCount: the daily increment of the number of empty files. An empty file is 0 MB in size.</description></item>
        /// <item><description>hotDataDayGrowthSize: the daily increment of the hot data size. Hot data refers to data accessed within the last 7 days.</description></item>
        /// <item><description>warmDataDayGrowthSize: the daily increment of the warm data size. Warm data refers to data not accessed within the last 7 days but accessed within the last 30 days.</description></item>
        /// <item><description>coldDataDayGrowthSize: the daily increment of the cold data size. Cold data refers to data not accessed within the last 30 days but accessed within the last 90 days.</description></item>
        /// <item><description>freezeDataDayGrowthSize: the daily increment of the frozen data size. Frozen data refers to data not accessed within the last 90 days.</description></item>
        /// <item><description>totalDataDayGrowthSize: the daily increment of the total data size.</description></item>
        /// <item><description>totalFileCountDayGrowthRatio: the day-over-day growth rate of the total number of files.</description></item>
        /// <item><description>largeFileCountDayGrowthRatio: the day-over-day growth rate of the number of large files. A large file is larger than 1 GB in size.</description></item>
        /// <item><description>mediumFileCountDayGrowthRatio: the day-over-day growth rate of the number of medium files. A medium file is 128 MB to 1 GB in size.</description></item>
        /// <item><description>smallFileCountDayGrowthRatio: the day-over-day growth rate of the number of small files. A small file is 10 MB to 128 MB in size.</description></item>
        /// <item><description>tinyFileCountDayGrowthRatio: the day-over-day growth rate of the number of tiny files. A tiny file is larger than 0 MB and smaller than 10 MB in size.</description></item>
        /// <item><description>emptyFileCountDayGrowthRatio: the day-over-day growth rate of the number of empty files. An empty file is 0 MB in size.</description></item>
        /// <item><description>hotDataSizeDayGrowthRatio: the day-over-day growth rate of the hot data size. Hot data refers to data accessed within the last 7 days.</description></item>
        /// <item><description>warmDataSizeDayGrowthRatio: the day-over-day growth rate of the warm data size. Warm data refers to data not accessed within the last 7 days but accessed within the last 30 days.</description></item>
        /// <item><description>coldDataSizeDayGrowthRatio: the day-over-day growth rate of the cold data size. Cold data refers to data not accessed within the last 30 days but accessed within the last 90 days.</description></item>
        /// <item><description>freezeDataSizeDayGrowthRatio: the day-over-day growth rate of the frozen data size. Frozen data refers to data not accessed within the last 90 days.</description></item>
        /// <item><description>totalDataSizeDayGrowthRatio: the day-over-day growth rate of the total data size.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>totalFileCount</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>ASC: ascending order.</para>
        /// </description></item>
        /// <item><description><para>DESC: descending order.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ASC</para>
        /// </summary>
        [NameInMap("OrderType")]
        [Validation(Required=false)]
        public string OrderType { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The list of table names used to filter the results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;dw.dwd_creta_service_order_long_renew_long_da&quot;]</para>
        /// </summary>
        [NameInMap("TableNames")]
        [Validation(Required=false)]
        public List<string> TableNames { get; set; }

    }

}
