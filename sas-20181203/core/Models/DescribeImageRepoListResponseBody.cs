// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeImageRepoListResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of onboarded image repositories.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("AddTargetCount")]
        [Validation(Required=false)]
        public int? AddTargetCount { get; set; }

        /// <summary>
        /// <para>The total number of image repositories.</para>
        /// 
        /// <b>Example:</b>
        /// <para>25</para>
        /// </summary>
        [NameInMap("AllTargetCount")]
        [Validation(Required=false)]
        public int? AllTargetCount { get; set; }

        /// <summary>
        /// <para>The number of excluded image repositories.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("DelTargetCount")]
        [Validation(Required=false)]
        public int? DelTargetCount { get; set; }

        /// <summary>
        /// <para>The list of image repositories.</para>
        /// </summary>
        [NameInMap("ImageRepoList")]
        [Validation(Required=false)]
        public List<DescribeImageRepoListResponseBodyImageRepoList> ImageRepoList { get; set; }
        public class DescribeImageRepoListResponseBodyImageRepoList : TeaModel {
            /// <summary>
            /// <para>Specifies whether the defense takes effect on the image repository. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>add</b>: takes effect.</description></item>
            /// <item><description><b>del</b>: does not take effect.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>add</para>
            /// </summary>
            [NameInMap("Flag")]
            [Validation(Required=false)]
            public string Flag { get; set; }

            /// <summary>
            /// <para>The number of images.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ImageCount")]
            [Validation(Required=false)]
            public int? ImageCount { get; set; }

            /// <summary>
            /// <para>The name of the container image repository.</para>
            /// 
            /// <b>Example:</b>
            /// <para>zeus</para>
            /// </summary>
            [NameInMap("RepoName")]
            [Validation(Required=false)]
            public string RepoName { get; set; }

            /// <summary>
            /// <para>The namespace of the container image repository.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sas-script</para>
            /// </summary>
            [NameInMap("RepoNamespace")]
            [Validation(Required=false)]
            public string RepoNamespace { get; set; }

        }

        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public DescribeImageRepoListResponseBodyPageInfo PageInfo { get; set; }
        public class DescribeImageRepoListResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of entries returned on the current page during paging in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The page number of the current page during paging in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The number of statistics information entries returned on each page during paging in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of image repositories.</para>
            /// 
            /// <b>Example:</b>
            /// <para>83</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request, which is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A4EB8B1C-1DEC-5E18-BCD0-D1BBB3936FA7</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
