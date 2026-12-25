// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ListDataCorrectPreCheckSQLResponseBody : TeaModel {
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
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The list of SQL statements in the precheck phase.</para>
        /// </summary>
        [NameInMap("PreCheckSQLList")]
        [Validation(Required=false)]
        public List<ListDataCorrectPreCheckSQLResponseBodyPreCheckSQLList> PreCheckSQLList { get; set; }
        public class ListDataCorrectPreCheckSQLResponseBodyPreCheckSQLList : TeaModel {
            /// <summary>
            /// <para>The estimated number of affected rows.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AffectRows")]
            [Validation(Required=false)]
            public long? AffectRows { get; set; }

            /// <summary>
            /// <para>The SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OPTIMIZE TABLE <c>Text_TableNames</c></para>
            /// </summary>
            [NameInMap("CheckSQL")]
            [Validation(Required=false)]
            public string CheckSQL { get; set; }

            /// <summary>
            /// <para>The ID of the database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1930****</para>
            /// </summary>
            [NameInMap("DbId")]
            [Validation(Required=false)]
            public long? DbId { get; set; }

            /// <summary>
            /// <para>The query key for the details of SQL review and optimization suggestions. You can call the <a href="https://help.aliyun.com/document_detail/265977.html">GetSQLReviewOptimizeDetail</a> operation based on this key to query the details of the SQL review and optimization suggestions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>b9e771fc6ec247dea6d06a32c777****</para>
            /// </summary>
            [NameInMap("SQLReviewQueryKey")]
            [Validation(Required=false)]
            public string SQLReviewQueryKey { get; set; }

            /// <summary>
            /// <para>The SQL review status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>WAITING</b>: Waiting for review.</description></item>
            /// <item><description><b>RUNNING</b>: Reviewing.</description></item>
            /// <item><description><b>IGNORE</b>: Review ignored.</description></item>
            /// <item><description><b>PASS</b>: Review passed.</description></item>
            /// <item><description><b>BLOCK</b>: Review failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>WAITING</para>
            /// </summary>
            [NameInMap("SqlReviewStatus")]
            [Validation(Required=false)]
            public string SqlReviewStatus { get; set; }

            /// <summary>
            /// <para>The type of the SQL statement, such as DELETE, UPDATE, or ALTER_TABLE.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OPTIMIZE</para>
            /// </summary>
            [NameInMap("SqlType")]
            [Validation(Required=false)]
            public string SqlType { get; set; }

            /// <summary>
            /// <para>The names of the tables involved in the data change.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Text_TableNames</para>
            /// </summary>
            [NameInMap("TableNames")]
            [Validation(Required=false)]
            public string TableNames { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>31853A2B-DC9D-5B39-8492-D2AC8BCF550E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The request was successful.</description></item>
        /// <item><description><b>false</b>: The request failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
