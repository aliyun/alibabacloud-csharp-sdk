// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListFunctionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PagingInfo")]
        [Validation(Required=false)]
        public ListFunctionsResponseBodyPagingInfo PagingInfo { get; set; }
        public class ListFunctionsResponseBodyPagingInfo : TeaModel {
            /// <summary>
            /// <para>The list of functions.</para>
            /// </summary>
            [NameInMap("Functions")]
            [Validation(Required=false)]
            public List<ListFunctionsResponseBodyPagingInfoFunctions> Functions { get; set; }
            public class ListFunctionsResponseBodyPagingInfoFunctions : TeaModel {
                /// <summary>
                /// <para>The list of ARM cluster resource files.</para>
                /// 
                /// <b>Example:</b>
                /// <para>xxx.jar,yyy.jar</para>
                /// </summary>
                [NameInMap("ArmResource")]
                [Validation(Required=false)]
                public string ArmResource { get; set; }

                /// <summary>
                /// <para>The fully qualified class name of the UDF.</para>
                /// 
                /// <b>Example:</b>
                /// <para>com.demo.Main</para>
                /// </summary>
                [NameInMap("ClassName")]
                [Validation(Required=false)]
                public string ClassName { get; set; }

                /// <summary>
                /// <para>The description of the command.</para>
                /// 
                /// <b>Example:</b>
                /// <para>testUdf(xx,yy)</para>
                /// </summary>
                [NameInMap("CommandDescription")]
                [Validation(Required=false)]
                public string CommandDescription { get; set; }

                /// <summary>
                /// <para>The timestamp when the UDF was created.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1655953028000</para>
                /// </summary>
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public long? CreateTime { get; set; }

                /// <summary>
                /// <para>The data source information of the UDF.</para>
                /// </summary>
                [NameInMap("DataSource")]
                [Validation(Required=false)]
                public ListFunctionsResponseBodyPagingInfoFunctionsDataSource DataSource { get; set; }
                public class ListFunctionsResponseBodyPagingInfoFunctionsDataSource : TeaModel {
                    /// <summary>
                    /// <para>The name of the data source.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>odps_first</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The type of the data source.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>odps</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The name of the database. This parameter is used only when the function type is EMR Function.</para>
                /// 
                /// <b>Example:</b>
                /// <para>EMR_lake</para>
                /// </summary>
                [NameInMap("DatabaseName")]
                [Validation(Required=false)]
                public string DatabaseName { get; set; }

                /// <summary>
                /// <para>The overall description of the function.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Description</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The content of the embedded function code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>print(&quot;hello,world!&quot;)</para>
                /// </summary>
                [NameInMap("EmbeddedCode")]
                [Validation(Required=false)]
                public string EmbeddedCode { get; set; }

                /// <summary>
                /// <para>The type of the embedded code.</para>
                /// <para>Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Python2</description></item>
                /// <item><description>Python3</description></item>
                /// <item><description>Java8</description></item>
                /// <item><description>Java11</description></item>
                /// <item><description>Java17</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Python2</para>
                /// </summary>
                [NameInMap("EmbeddedCodeType")]
                [Validation(Required=false)]
                public string EmbeddedCodeType { get; set; }

                /// <summary>
                /// <para>The type of the embedded resource.</para>
                /// <para>Valid values:</para>
                /// <list type="bullet">
                /// <item><description>File: regular resource file</description></item>
                /// <item><description>Embedded: embedded resource</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>File</para>
                /// </summary>
                [NameInMap("EmbeddedResourceType")]
                [Validation(Required=false)]
                public string EmbeddedResourceType { get; set; }

                /// <summary>
                /// <para>The description of the example.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Example description &gt;&gt;&gt; select tsetUdf(xx,yy);
                /// abc</para>
                /// </summary>
                [NameInMap("ExampleDescription")]
                [Validation(Required=false)]
                public string ExampleDescription { get; set; }

                /// <summary>
                /// <para>The implementation code of the function and the list of resource files.</para>
                /// 
                /// <b>Example:</b>
                /// <para>xxx.jar,yyy.jar</para>
                /// </summary>
                [NameInMap("FileResource")]
                [Validation(Required=false)]
                public string FileResource { get; set; }

                /// <summary>
                /// <para>The unique identifier of the UDF.</para>
                /// <remarks>
                /// <para>Notice: Before SDK version 8.0.0, this field is of the Long type. In SDK version 8.0.0 and later, this field is of the String type. <b>This change does not affect the normal use of the SDK, and the parameter is still returned based on the type defined in the SDK</b>. However, if you upgrade the SDK across version 8.0.0, the type change may cause project compilation failures. In this case, you must manually correct the data type.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>580667964888595XXXX</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The time when the UDF was updated.</para>
                /// <para>The value is a 13-digit timestamp, such as <c>1655953028000</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1655953028000</para>
                /// </summary>
                [NameInMap("ModifyTime")]
                [Validation(Required=false)]
                public long? ModifyTime { get; set; }

                /// <summary>
                /// <para>The name of the UDF.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Function name</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The owner of the UDF.</para>
                /// 
                /// <b>Example:</b>
                /// <para>110755000425XXXX</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The description of the parameters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>xx: parameter information XXX
                /// yy: parameter information YYY</para>
                /// </summary>
                [NameInMap("ParameterDescription")]
                [Validation(Required=false)]
                public string ParameterDescription { get; set; }

                /// <summary>
                /// <para>The ID of the project to which the UDF belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>307XXX</para>
                /// </summary>
                [NameInMap("ProjectId")]
                [Validation(Required=false)]
                public long? ProjectId { get; set; }

                /// <summary>
                /// <para>The description of the return value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The return value is a string.</para>
                /// </summary>
                [NameInMap("ReturnValueDescription")]
                [Validation(Required=false)]
                public string ReturnValueDescription { get; set; }

                /// <summary>
                /// <para>The information about the runtime resource group.</para>
                /// </summary>
                [NameInMap("RuntimeResource")]
                [Validation(Required=false)]
                public ListFunctionsResponseBodyPagingInfoFunctionsRuntimeResource RuntimeResource { get; set; }
                public class ListFunctionsResponseBodyPagingInfoFunctionsRuntimeResource : TeaModel {
                    /// <summary>
                    /// <para>The ID of the runtime resource group.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>S_resgrop_xxx</para>
                    /// </summary>
                    [NameInMap("ResourceGroupId")]
                    [Validation(Required=false)]
                    public string ResourceGroupId { get; set; }

                }

                /// <summary>
                /// <para>The script information of the UDF.</para>
                /// </summary>
                [NameInMap("Script")]
                [Validation(Required=false)]
                public ListFunctionsResponseBodyPagingInfoFunctionsScript Script { get; set; }
                public class ListFunctionsResponseBodyPagingInfoFunctionsScript : TeaModel {
                    /// <summary>
                    /// <para>The ID of the script.</para>
                    /// <remarks>
                    /// <para>Notice: Before SDK version 8.0.0, this field is of the Long type. In SDK version 8.0.0 and later, this field is of the String type. <b>This change does not affect the normal use of the SDK, and the parameter is still returned based on the type defined in the SDK</b>. However, if you upgrade the SDK across version 8.0.0, the type change may cause project compilation failures. In this case, you must manually correct the data type.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>652567824470354XXXX</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The path of the script.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>XXX/OpenAPI/function/function_name</para>
                    /// </summary>
                    [NameInMap("Path")]
                    [Validation(Required=false)]
                    public string Path { get; set; }

                    /// <summary>
                    /// <para>The runtime.</para>
                    /// </summary>
                    [NameInMap("Runtime")]
                    [Validation(Required=false)]
                    public ListFunctionsResponseBodyPagingInfoFunctionsScriptRuntime Runtime { get; set; }
                    public class ListFunctionsResponseBodyPagingInfoFunctionsScriptRuntime : TeaModel {
                        /// <summary>
                        /// <para>The command.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ODPS_FUNCTION</para>
                        /// </summary>
                        [NameInMap("Command")]
                        [Validation(Required=false)]
                        public string Command { get; set; }

                    }

                }

                /// <summary>
                /// <para>The type of the UDF.</para>
                /// <para>Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Math: mathematical operation functions</description></item>
                /// <item><description>Aggregate: aggregate functions</description></item>
                /// <item><description>String: string processing functions</description></item>
                /// <item><description>Date: date functions</description></item>
                /// <item><description>Analytic: window functions</description></item>
                /// <item><description>Other: other functions</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Math</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The page number of the returned data.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNumber")]
            [Validation(Required=false)]
            public int? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of entries returned per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries that meet the filter conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>294</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The request ID. You can use this ID to troubleshoot errors.</para>
        /// 
        /// <b>Example:</b>
        /// <para>89FB2BF0-EB00-5D03-9C34-05931001XXXX</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
