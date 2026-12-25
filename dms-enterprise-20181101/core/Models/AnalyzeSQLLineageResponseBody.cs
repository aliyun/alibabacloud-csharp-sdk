// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class AnalyzeSQLLineageResponseBody : TeaModel {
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
        /// <para>The error message returned if the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The result set of the SQL lineage relationships.</para>
        /// </summary>
        [NameInMap("LineageResult")]
        [Validation(Required=false)]
        public AnalyzeSQLLineageResponseBodyLineageResult LineageResult { get; set; }
        public class AnalyzeSQLLineageResponseBodyLineageResult : TeaModel {
            /// <summary>
            /// <para>The list of lineage relationship details.</para>
            /// </summary>
            [NameInMap("Lineages")]
            [Validation(Required=false)]
            public List<AnalyzeSQLLineageResponseBodyLineageResultLineages> Lineages { get; set; }
            public class AnalyzeSQLLineageResponseBodyLineageResultLineages : TeaModel {
                /// <summary>
                /// <para>The destination.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dmstest.a.id</para>
                /// </summary>
                [NameInMap("Dst")]
                [Validation(Required=false)]
                public string Dst { get; set; }

                /// <summary>
                /// <para>The type of the lineage relationship. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>FIELD_DEPEND_FIELD</b>: Field-to-field dependency.</description></item>
                /// <item><description><b>TABLE_DEPEND_TABLE</b>: Table-to-table dependency.</description></item>
                /// <item><description><b>FIELD_INFLU_TABLE</b>: Field-to-table impact.</description></item>
                /// <item><description><b>FIELD_INFLU_FIELD</b>: Field-to-field impact.</description></item>
                /// <item><description><b>TABLE_INFLU_FIELD</b>: Table-to-field impact.</description></item>
                /// <item><description><b>FIELD_JOIN_FIELD</b>: Field-to-field join.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>FIELD_DEPEND_FIELD</para>
                /// </summary>
                [NameInMap("LineageType")]
                [Validation(Required=false)]
                public string LineageType { get; set; }

                /// <summary>
                /// <para>The operation type, which indicates the location where the lineage is generated. For example, if the operation type is SELECT, it indicates that the lineage relationship originates from a SELECT statement.</para>
                /// <remarks>
                /// <para>This field is an extended field and is not currently used.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>SELECT</para>
                /// </summary>
                [NameInMap("OperType")]
                [Validation(Required=false)]
                public string OperType { get; set; }

                /// <summary>
                /// <para>The processing details. This parameter is available only for field-to-field dependencies (FIELD_DEPEND_FIELD).</para>
                /// </summary>
                [NameInMap("ProcessDetail")]
                [Validation(Required=false)]
                public AnalyzeSQLLineageResponseBodyLineageResultLineagesProcessDetail ProcessDetail { get; set; }
                public class AnalyzeSQLLineageResponseBodyLineageResultLineagesProcessDetail : TeaModel {
                    /// <summary>
                    /// <para>The calculation method. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>DIRECT</b>: No function or expression is used for processing.</description></item>
                    /// <item><description><b>EXPR</b>: A function or expression is used for processing.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>DIRECT</para>
                    /// </summary>
                    [NameInMap("CalWay")]
                    [Validation(Required=false)]
                    public string CalWay { get; set; }

                    /// <summary>
                    /// <para>The SQL snippet for field processing.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>dmstest.b.id</para>
                    /// </summary>
                    [NameInMap("Code")]
                    [Validation(Required=false)]
                    public string Code { get; set; }

                }

                /// <summary>
                /// <para>The source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dmstest.b.id</para>
                /// </summary>
                [NameInMap("Src")]
                [Validation(Required=false)]
                public string Src { get; set; }

            }

            /// <summary>
            /// <para>The metadata information of tables and fields.</para>
            /// </summary>
            [NameInMap("ObjectMetadata")]
            [Validation(Required=false)]
            public List<AnalyzeSQLLineageResponseBodyLineageResultObjectMetadata> ObjectMetadata { get; set; }
            public class AnalyzeSQLLineageResponseBodyLineageResultObjectMetadata : TeaModel {
                /// <summary>
                /// <para>The list of fields.</para>
                /// </summary>
                [NameInMap("Fields")]
                [Validation(Required=false)]
                public List<AnalyzeSQLLineageResponseBodyLineageResultObjectMetadataFields> Fields { get; set; }
                public class AnalyzeSQLLineageResponseBodyLineageResultObjectMetadataFields : TeaModel {
                    /// <summary>
                    /// <para>The name of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>dmstest.a.id</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                }

                /// <summary>
                /// <para>The name of the object.</para>
                /// 
                /// <b>Example:</b>
                /// <para>a</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The source from which the metadata is obtained. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>DDL</b>: The metadata definitions of databases and tables parsed from SQL statements or collected by DMS.</description></item>
                /// <item><description><b>LINEAGE</b>: The results parsed from lineage analysis.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>DDL</para>
                /// </summary>
                [NameInMap("Source")]
                [Validation(Required=false)]
                public string Source { get; set; }

                /// <summary>
                /// <para>The object type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>TABLE</b>: Table.</description></item>
                /// <item><description><b>VIEW</b>: View.</description></item>
                /// <item><description><b>TMP_TABLE</b>: Temporary table.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>TABLE</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B4B07137-F6AE-4756-8474-7F92BB6C4E04</para>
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
