// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeImageListRequest : TeaModel {
        /// <summary>
        /// <para>The page number of the page to return. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The name of the image repository. Exact match filtering is applied. If you do not specify this parameter, no filter is applied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opa-test</para>
        /// </summary>
        [NameInMap("RepoName")]
        [Validation(Required=false)]
        public string RepoName { get; set; }

        /// <summary>
        /// <para>The risk status of the image for exact match filtering. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>YES</b>: The image has risks.</description></item>
        /// <item><description><b>NO</b>: The image has no risks.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>YES</para>
        /// </summary>
        [NameInMap("RiskStatus")]
        [Validation(Required=false)]
        public string RiskStatus { get; set; }

    }

}
