// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class GenerateSqlFromNLResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GenerateSqlFromNLResponseBodyData Data { get; set; }
        public class GenerateSqlFromNLResponseBodyData : TeaModel {
            /// <summary>
            /// <para>A list of knowledge items referenced during SQL generation.</para>
            /// </summary>
            [NameInMap("KnowledgeReferences")]
            [Validation(Required=false)]
            public List<GenerateSqlFromNLResponseBodyDataKnowledgeReferences> KnowledgeReferences { get; set; }
            public class GenerateSqlFromNLResponseBodyDataKnowledgeReferences : TeaModel {
                /// <summary>
                /// <para>The content of the knowledge item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;Status&quot;: &quot;OK&quot;}</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The status of the knowledge item. Valid values include <c>to_complete</c>, <c>to_review</c>, <c>to_verify</c>, and <c>verified</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>verified</para>
                /// </summary>
                [NameInMap("Level")]
                [Validation(Required=false)]
                public string Level { get; set; }

                /// <summary>
                /// <para>The name of the knowledge item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sample_tbl</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

            /// <summary>
            /// <para>The natural language question provided as input.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Query the number of user visits today</para>
            /// </summary>
            [NameInMap("Question")]
            [Validation(Required=false)]
            public string Question { get; set; }

            /// <summary>
            /// <para>A list of similar SQL statements.</para>
            /// </summary>
            [NameInMap("SimilarSql")]
            [Validation(Required=false)]
            public List<GenerateSqlFromNLResponseBodyDataSimilarSql> SimilarSql { get; set; }
            public class GenerateSqlFromNLResponseBodyDataSimilarSql : TeaModel {
                /// <summary>
                /// <para>The natural language question.</para>
                /// 
                /// <b>Example:</b>
                /// <para>How many visits does instance xxx have?</para>
                /// </summary>
                [NameInMap("Question")]
                [Validation(Required=false)]
                public string Question { get; set; }

                /// <summary>
                /// <para>The confidence score for the generated SQL statement, ranging from 0 to 1. A higher score indicates greater confidence.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.52</para>
                /// </summary>
                [NameInMap("Score")]
                [Validation(Required=false)]
                public string Score { get; set; }

                /// <summary>
                /// <para>A similar SQL statement.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SELECT * WHERE ResourceType = &quot;ACS::ECS::Instance&quot; AND ResourceGroupId != &quot;rg-xxx&quot;</para>
                /// </summary>
                [NameInMap("Sql")]
                [Validation(Required=false)]
                public string Sql { get; set; }

                /// <summary>
                /// <para>The thought process used to generate the SQL statement.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Metric: The user asked about the xx metric. Based on the context, xxx needs to be calculated. Dimension (filter condition): The user&quot;s question mentions the xx condition. Based on the context, the core dimension is xxx. In conclusion, the xxx table and the xxx columns are required. Among the columns, xxx is selected as the projection, xxx is used as the filter condition, and xxx is used as the grouping condition.</para>
                /// </summary>
                [NameInMap("Thought")]
                [Validation(Required=false)]
                public string Thought { get; set; }

            }

            /// <summary>
            /// <para>The generated SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT * FROM table WHERE condition;</para>
            /// </summary>
            [NameInMap("Sql")]
            [Validation(Required=false)]
            public string Sql { get; set; }

            /// <summary>
            /// <para>A list of tables used to generate the SQL statement.</para>
            /// </summary>
            [NameInMap("Tables")]
            [Validation(Required=false)]
            public List<GenerateSqlFromNLResponseBodyDataTables> Tables { get; set; }
            public class GenerateSqlFromNLResponseBodyDataTables : TeaModel {
                /// <summary>
                /// <para>The name of the table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ins_1.db1.table1</para>
                /// </summary>
                [NameInMap("TableName")]
                [Validation(Required=false)]
                public string TableName { get; set; }

            }

            /// <summary>
            /// <para>The thought process used to generate the SQL statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The SQL statement was generated based on the analysis of the user’s question and the provided knowledge.</para>
            /// </summary>
            [NameInMap("Thought")]
            [Validation(Required=false)]
            public string Thought { get; set; }

        }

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
        /// <para>The request ID. You can use this ID to locate logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0C1CB646-1DE4-4AD0-B4A4-7D47DD52E931</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful.</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: The request was successful.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: The request failed.</para>
        /// </description></item>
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
