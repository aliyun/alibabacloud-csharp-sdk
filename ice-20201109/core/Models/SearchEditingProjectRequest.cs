// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SearchEditingProjectRequest : TeaModel {
        /// <summary>
        /// <para>The creation source. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>OpenAPI: OpenAPI.</para>
        /// </description></item>
        /// <item><description><para>AliyunConsole: Alibaba Cloud console.</para>
        /// </description></item>
        /// <item><description><para>WebSDK: WebSDK.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>WebSDK</para>
        /// </summary>
        [NameInMap("CreateSource")]
        [Validation(Required=false)]
        public string CreateSource { get; set; }

        /// <summary>
        /// <para>The end time of the creation time. The time is in the yyyy-MM-ddTHH:mm:ssZ format (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2017-01-11T12:00:00Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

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
        /// <para>The type of the editing project. Default value: EditingProject.</para>
        /// <para>Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>EditingProject: Standard editing project. This is the default value.</para>
        /// </description></item>
        /// <item><description><para>LiveEditingProject: Live editing project.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>EditingProject</para>
        /// </summary>
        [NameInMap("ProjectType")]
        [Validation(Required=false)]
        public string ProjectType { get; set; }

        /// <summary>
        /// <para>The sorting method for the results. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>CreationTime:Desc: Sort by creation time in descending order. This is the default value.</para>
        /// </description></item>
        /// <item><description><para>CreationTime:Asc: Sort by creation time in ascending order.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CreationTime:Desc</para>
        /// </summary>
        [NameInMap("SortBy")]
        [Validation(Required=false)]
        public string SortBy { get; set; }

        /// <summary>
        /// <para>The start time of the creation time. The time is in the yyyy-MM-ddTHH:mm:ssZ format (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2017-01-11T12:00:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The status of the cloud editing project. Separate multiple values with commas (,). By default, all cloud editing projects are retrieved.</para>
        /// <para>Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Draft: draft.</para>
        /// </description></item>
        /// <item><description><para>Producing: producing.</para>
        /// </description></item>
        /// <item><description><para>Produced: produced.</para>
        /// </description></item>
        /// <item><description><para>ProduceFailed: production failed.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Producing</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The templatetype. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Timeline: timeline.</para>
        /// </description></item>
        /// <item><description><para>VETemplate: advanced template.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Timeline</para>
        /// </summary>
        [NameInMap("TemplateType")]
        [Validation(Required=false)]
        public string TemplateType { get; set; }

    }

}
