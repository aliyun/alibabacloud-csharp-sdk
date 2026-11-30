// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListHotwordLibrariesRequest : TeaModel {
        /// <summary>
        /// <para>The end time for filtering. The time is in ISO 8601 format and uses UTC time (ending with Z).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2020-12-26T04:11:10Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The maximum number of records returned for the current request.</para>
        /// <para>Maximum value: 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The name of the hotword library.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hotword library name</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The position from which to start reading.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>73f33c91-d59383e8280b</b></b></para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The page number. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNo")]
        [Validation(Required=false)]
        public long? PageNo { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 10. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The sorting parameter. By default, the results are sorted in descending order of creation time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CreationTime:Desc</para>
        /// </summary>
        [NameInMap("SortBy")]
        [Validation(Required=false)]
        public string SortBy { get; set; }

        /// <summary>
        /// <para>The start time for filtering. The time is in ISO 8601 format and uses UTC time (ending with Z).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2020-12-26T04:11:10Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The scenarios of the hotword library. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ASR: ASR intelligent text recognition.</description></item>
        /// <item><description>StructuredMediaAssets: Structured media assets.</description></item>
        /// <item><description>VideoTranslation: Video translation.
        /// Once a hotword library is created, this field cannot be modified.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ASR</para>
        /// </summary>
        [NameInMap("UsageScenario")]
        [Validation(Required=false)]
        public string UsageScenario { get; set; }

    }

}
