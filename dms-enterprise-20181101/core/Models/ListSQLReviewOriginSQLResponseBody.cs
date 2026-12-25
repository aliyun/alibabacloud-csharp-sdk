// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ListSQLReviewOriginSQLResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned if the API call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The list of parsed SQL statements.</para>
        /// </summary>
        [NameInMap("OriginSQLList")]
        [Validation(Required=false)]
        public List<ListSQLReviewOriginSQLResponseBodyOriginSQLList> OriginSQLList { get; set; }
        public class ListSQLReviewOriginSQLResponseBodyOriginSQLList : TeaModel {
            /// <summary>
            /// <para>The check result. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>new</b>: waiting for analysis</description></item>
            /// <item><description><b>unknown</b>: parsing exception</description></item>
            /// <item><description><b>check_not_pass</b>: check failed</description></item>
            /// <item><description><b>check_pass</b>: check passed</description></item>
            /// <item><description><b>force_pass</b>: manually approved</description></item>
            /// <item><description><b>force_not_pass</b>: manually rejected</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>check_pass</para>
            /// </summary>
            [NameInMap("CheckStatus")]
            [Validation(Required=false)]
            public string CheckStatus { get; set; }

            /// <summary>
            /// <para>The time when the SQL statement was checked.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-06-09 21:07:00</para>
            /// </summary>
            [NameInMap("CheckedTime")]
            [Validation(Required=false)]
            public string CheckedTime { get; set; }

            /// <summary>
            /// <para>The ID of the file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>858***</para>
            /// </summary>
            [NameInMap("FileId")]
            [Validation(Required=false)]
            public long? FileId { get; set; }

            /// <summary>
            /// <para>The name of the file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test.sql</para>
            /// </summary>
            [NameInMap("FileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

            /// <summary>
            /// <para>The statistics on SQL review optimization suggestions (JSON character string). Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>MUST_IMPROVE</b>: must be improved</description></item>
            /// <item><description><b>POTENTIAL_ISSUE</b>: potential issue</description></item>
            /// <item><description><b>SUGGEST_IMPROVE</b>: suggested improvement</description></item>
            /// <item><description><b>USEDMSTOOLKIT</b>: use lock-free structure change</description></item>
            /// <item><description><b>USEDMSDML_UNLOCK</b>: use lock-free data change</description></item>
            /// <item><description><b>TABLEINDEXSUGGEST</b>: index recommendation</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;SUGGEST_IMPROVE&quot;:2,&quot;POTENTIAL_ISSUE&quot;:1}</para>
            /// </summary>
            [NameInMap("ReviewSummary")]
            [Validation(Required=false)]
            public string ReviewSummary { get; set; }

            /// <summary>
            /// <para>The SQL content in the file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CREATE TABLE <c>test_sql_review_table</c> (
            ///   <c>id</c> bigint(20) unsigned NOT NULL AUTO_INCREMENT,
            ///   <c>gmt_create</c> datetime NOT NULL,
            ///   <c>name</c> varchar(256) DEFAULT NULL
            /// ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;</para>
            /// </summary>
            [NameInMap("SQLContent")]
            [Validation(Required=false)]
            public string SQLContent { get; set; }

            /// <summary>
            /// <para>The ID of the SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1111</para>
            /// </summary>
            [NameInMap("SQLId")]
            [Validation(Required=false)]
            public long? SQLId { get; set; }

            /// <summary>
            /// <para>The name of the SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>getByPk</para>
            /// </summary>
            [NameInMap("SQLName")]
            [Validation(Required=false)]
            public string SQLName { get; set; }

            /// <summary>
            /// <para>The key used to query the information about SQL review optimization suggestions. You can call the <a href="https://help.aliyun.com/document_detail/465919.html">GetSQLReviewOptimizeDetail</a> operation based on this key to obtain the details.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6e9a4bc6867a4174a96b23c8b48b****</para>
            /// </summary>
            [NameInMap("SQLReviewQueryKey")]
            [Validation(Required=false)]
            public string SQLReviewQueryKey { get; set; }

            /// <summary>
            /// <para>The value obtained by applying the MD5 hash algorithm to the SQL content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c7992dc1b681c6733894aded7834f423</para>
            /// </summary>
            [NameInMap("SqlHash")]
            [Validation(Required=false)]
            public string SqlHash { get; set; }

            /// <summary>
            /// <para>The description of the check result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Check passed</para>
            /// </summary>
            [NameInMap("StatusDesc")]
            [Validation(Required=false)]
            public string StatusDesc { get; set; }

        }

        /// <summary>
        /// <para>The request ID, which is used to locate logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A00863F-6366-5583-9B96-891DC8D8F88A</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The request is successful.</description></item>
        /// <item><description>false: The request fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The number of SQL statements contained in the file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
