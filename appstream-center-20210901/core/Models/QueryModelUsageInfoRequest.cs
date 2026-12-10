// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210901.Models
{
    public class QueryModelUsageInfoRequest : TeaModel {
        /// <summary>
        /// <para>The business type. This parameter is required and has no default value. The mapping between business types and valid values is as follows:</para>
        /// <list type="bullet">
        /// <item><description>1: Enterprise Edition.</description></item>
        /// <item><description>10: Personal Edition.</description></item>
        /// <item><description>20: Commercial Edition.</description></item>
        /// <item><description>70: Agentic Computer.</description></item>
        /// </list>
        /// <para><b>The API directly queries the model usage of the current account based on the specified BizType and does not automatically convert or replace the business type.</b> To query the usage of the Agentic Computer business, you must explicitly set BizType to 70. The usage of different business types is calculated separately.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("BizType")]
        [Validation(Required=false)]
        public int? BizType { get; set; }

        /// <summary>
        /// <para>The end date of the custom query. The format is yyyy-MM-dd. The date is interpreted as a calendar day in the Asia/Shanghai (UTC+8) time zone and includes the current day. The value is a date string and does not include hours, minutes, seconds, or a time zone suffix.</para>
        /// <para><b>This parameter can be specified only when StatDateType is set to 1d, and it must be specified or omitted together with StartDate.</b> The end date cannot be earlier than the start date. The total number of days, including the start and end dates, cannot exceed 90. If you do not use a custom date, omit these two parameters directly. Do not pass empty strings or blank spaces.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-08-07</para>
        /// </summary>
        [NameInMap("EndDate")]
        [Validation(Required=false)]
        public string EndDate { get; set; }

        /// <summary>
        /// <para>The model type filter. If this parameter is not specified or an empty string is passed, no filtering by type is performed. The value is case-insensitive:</para>
        /// <list type="bullet">
        /// <item><description>LLM: Large language model.</description></item>
        /// <item><description>IMAGE: Image model.</description></item>
        /// <item><description>VIDEO: Video model.</description></item>
        /// <item><description>AUDIO: Audio model.</description></item>
        /// <item><description>EMBEDDING: Embedding model.</description></item>
        /// </list>
        /// <para>Non-empty values do not support leading or trailing spaces. Any non-empty value other than the preceding values causes parameter validation to fail.</para>
        /// 
        /// <b>Example:</b>
        /// <para>LLM</para>
        /// </summary>
        [NameInMap("ModelType")]
        [Validation(Required=false)]
        public string ModelType { get; set; }

        /// <summary>
        /// <para>The start date of the custom query. The format is yyyy-MM-dd. The date is interpreted as a calendar day in the Asia/Shanghai (UTC+8) time zone and includes the current day. The value is a date string and does not include hours, minutes, seconds, or a time zone suffix.</para>
        /// <para><b>This parameter can be specified only when StatDateType is set to 1d, and it must be specified or omitted together with EndDate.</b> The start date cannot be later than the end date. The total number of days, including the start and end dates, must be between 1 and 90. If both parameters are omitted, the cumulative usage for today is queried. If you do not use a custom date, omit these two parameters directly. Do not pass empty strings or blank spaces.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-08-01</para>
        /// </summary>
        [NameInMap("StartDate")]
        [Validation(Required=false)]
        public string StartDate { get; set; }

        /// <summary>
        /// <para>The statistical window. This parameter is required, has no default value, is case-sensitive, and does not support leading or trailing spaces. Time boundaries are calculated based on <b>Asia/Shanghai (UTC+8)</b>.</para>
        /// <list type="bullet">
        /// <item><description>24h: The last 24 hours up to the most recent available statistical cutoff time. The cutoff time corresponds to the current hour or the previous hour.</description></item>
        /// <item><description>1d: If the start and end dates are not specified, the cumulative usage for today is queried. If both StartDate and EndDate are specified, the usage for the specified calendar day range is queried.</description></item>
        /// <item><description>1w: The last 7 days up to the day of the request. If the statistical results for the current day are unavailable, the results from the previous day are not used.</description></item>
        /// <item><description>30d: The last 30 days up to the day of the request. If the statistical results for the current day are unavailable, the results from the previous day are not used.</description></item>
        /// <item><description>1y: The statistical results for the last 365 days. If the results for the current year are unavailable, the statistical results for the previous year may be returned, and the actual coverage may be earlier than the day of the request. This API does not return the statistical cutoff time for this result, so you cannot use it to confirm whether the data has been updated to the current day.</description></item>
        /// </list>
        /// <para><b>Only 1d supports custom date ranges</b>. Do not specify start and end dates for other windows.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1d</para>
        /// </summary>
        [NameInMap("StatDateType")]
        [Validation(Required=false)]
        public string StatDateType { get; set; }

    }

}
