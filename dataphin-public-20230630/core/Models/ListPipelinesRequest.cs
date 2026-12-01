// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListPipelinesRequest : TeaModel {
        /// <summary>
        /// <para>The request context.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Context")]
        [Validation(Required=false)]
        public ListPipelinesRequestContext Context { get; set; }
        public class ListPipelinesRequestContext : TeaModel {
            /// <summary>
            /// <para>The environment identifier. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>DEV: Development environment.</description></item>
            /// <item><description>PROD: Production environment. This is the default value.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PROD</para>
            /// </summary>
            [NameInMap("Env")]
            [Validation(Required=false)]
            public string Env { get; set; }

            /// <summary>
            /// <para>The project ID.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7128268454335680</para>
            /// </summary>
            [NameInMap("ProjectId")]
            [Validation(Required=false)]
            public long? ProjectId { get; set; }

        }

        /// <summary>
        /// <para>The query parameters.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("ListCommand")]
        [Validation(Required=false)]
        public ListPipelinesRequestListCommand ListCommand { get; set; }
        public class ListPipelinesRequestListCommand : TeaModel {
            /// <summary>
            /// <para>The list of creator user IDs used for filtering. If this parameter is left empty, no filtering is applied. If multiple IDs are specified, they are evaluated with an OR logical operator.</para>
            /// </summary>
            [NameInMap("CreatorList")]
            [Validation(Required=false)]
            public List<string> CreatorList { get; set; }

            /// <summary>
            /// <para>The list of development owner user IDs used for filtering. If this parameter is left empty, no filtering is applied. If multiple IDs are specified, they are evaluated with an OR logical operator.</para>
            /// </summary>
            [NameInMap("DevelopOwnerList")]
            [Validation(Required=false)]
            public List<string> DevelopOwnerList { get; set; }

            /// <summary>
            /// <para>The list of full paths of the directories to query. If this parameter is left empty, the root directory is queried.</para>
            /// </summary>
            [NameInMap("Directories")]
            [Validation(Required=false)]
            public List<string> Directories { get; set; }

            /// <summary>
            /// <para>Specifies whether it is an exact match for the node name. Default value: false.</para>
            /// </summary>
            [NameInMap("ExactMatch")]
            [Validation(Required=false)]
            public bool? ExactMatch { get; set; }

            /// <summary>
            /// <para>The list of keywords for the task name. This parameter is optional. If it is left empty, no filtering by name is applied. For exact match, this is a list of full names. For fuzzy match, this is a list of keywords. If multiple keywords are specified, they are evaluated with an OR logical operator.</para>
            /// </summary>
            [NameInMap("Keywords")]
            [Validation(Required=false)]
            public List<string> Keywords { get; set; }

            /// <summary>
            /// <para>The cursor for the next page. Leave this parameter empty for the first page. For subsequent pages, pass the NextCursor value returned from the previous page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("NextCursor")]
            [Validation(Required=false)]
            public long? NextCursor { get; set; }

            /// <summary>
            /// <para>The list of O&amp;M owner user IDs used for filtering. If this parameter is left empty, no filtering is applied. If multiple IDs are specified, they are evaluated with an OR logical operator.</para>
            /// </summary>
            [NameInMap("OpsOwnerList")]
            [Validation(Required=false)]
            public List<string> OpsOwnerList { get; set; }

            /// <summary>
            /// <para>The page number. Default value: 1. The value starts from 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("PageNum")]
            [Validation(Required=false)]
            public int? PageNum { get; set; }

            /// <summary>
            /// <para>The number of entries per page. Default value: 10. Maximum value: 100.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The list of task types. Default value: [0]. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>0: Offline integration.</description></item>
            /// <item><description>1: Real-time integration.</description></item>
            /// <item><description>13: Data ingestion.</description></item>
            /// <item><description>14: Offline unstructured workflow.</description></item>
            /// <item><description>15: Real-time unstructured workflow.</description></item>
            /// <item><description>16: Online unstructured workflow.
            /// If null or an empty list is passed, the default value [0] is used.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("PipelineTypeList")]
            [Validation(Required=false)]
            public List<int?> PipelineTypeList { get; set; }

            /// <summary>
            /// <para>Specifies whether to recursively query subdirectories. Default value: false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Recursive")]
            [Validation(Required=false)]
            public bool? Recursive { get; set; }

            /// <summary>
            /// <para>The list of schedule types used for filtering. If this parameter is left empty, no filtering is applied. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>1: Periodic scheduling.</description></item>
            /// <item><description>3: Manual scheduling.</description></item>
            /// <item><description>5: Real-time scheduling.</description></item>
            /// <item><description>7: Online workflow.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("ScheduleTypeList")]
            [Validation(Required=false)]
            public List<int?> ScheduleTypeList { get; set; }

            /// <summary>
            /// <para>The list of submit statuses used for filtering. If this parameter is left empty, no filtering is applied. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>DRAFT: Draft.</description></item>
            /// <item><description>SUBMITTING: Submitting.</description></item>
            /// <item><description>SUBMITTED: Submitted.</description></item>
            /// <item><description>PUBLISHED: Published.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("SubmitStatusList")]
            [Validation(Required=false)]
            public List<string> SubmitStatusList { get; set; }

            /// <summary>
            /// <para>The list of tag names used for filtering. If this parameter is left empty, no filtering is applied. If multiple tag names are specified, they are evaluated with an OR logical operator.</para>
            /// </summary>
            [NameInMap("TagList")]
            [Validation(Required=false)]
            public List<string> TagList { get; set; }

            /// <summary>
            /// <para>The total number of records.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1233</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpTenantId")]
        [Validation(Required=false)]
        public long? OpTenantId { get; set; }

        /// <summary>
        /// <para>The ID of the operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

    }

}
