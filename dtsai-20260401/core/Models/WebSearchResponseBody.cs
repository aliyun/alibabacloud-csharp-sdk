// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DtsAI20260401.Models
{
    public class WebSearchResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ErrorMessage Code</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ErrorMessage Example</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The search query statement returned when the synchronous search is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Spring Boot</para>
        /// </summary>
        [NameInMap("Query")]
        [Validation(Required=false)]
        public string Query { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A30D0930-xxxx-xxxx-xxxx-C2C661CC8B58</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of screenshots of the search engine result pages returned when the synchronous search is successful and IncludeScreenshot is set to true. An empty array is returned if no screenshots are available.</para>
        /// </summary>
        [NameInMap("SearchPageScreenshots")]
        [Validation(Required=false)]
        public List<WebSearchResponseBodySearchPageScreenshots> SearchPageScreenshots { get; set; }
        public class WebSearchResponseBodySearchPageScreenshots : TeaModel {
            /// <summary>
            /// <para>The Base64 encoding of the original screenshot bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jZ1sAAAAASUVORK5CYII=</para>
            /// </summary>
            [NameInMap("DataBase64")]
            [Validation(Required=false)]
            public string DataBase64 { get; set; }

            /// <summary>
            /// <para>The error message returned when the screenshot generation for the page fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TargetClosedError</para>
            /// </summary>
            [NameInMap("Error")]
            [Validation(Required=false)]
            public string Error { get; set; }

            /// <summary>
            /// <para>The media type of the screenshot data, such as image/jpeg.</para>
            /// 
            /// <b>Example:</b>
            /// <para>image/png</para>
            /// </summary>
            [NameInMap("MimeType")]
            [Validation(Required=false)]
            public string MimeType { get; set; }

            /// <summary>
            /// <para>The starting offset of the search engine result page, starting from 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("PageOffset")]
            [Validation(Required=false)]
            public int? PageOffset { get; set; }

            /// <summary>
            /// <para>The URL of the search engine result page for which the screenshot is generated.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://www.baidu.com/s?wd=DTS">https://www.baidu.com/s?wd=DTS</a></para>
            /// </summary>
            [NameInMap("PageUrl")]
            [Validation(Required=false)]
            public string PageUrl { get; set; }

            /// <summary>
            /// <para>The list of result URLs on the search result page.</para>
            /// </summary>
            [NameInMap("ResultUrls")]
            [Validation(Required=false)]
            public List<string> ResultUrls { get; set; }

            /// <summary>
            /// <para>The search engine that generated the result page screenshot.</para>
            /// 
            /// <b>Example:</b>
            /// <para>baidu</para>
            /// </summary>
            [NameInMap("SearchEngine")]
            [Validation(Required=false)]
            public string SearchEngine { get; set; }

        }

        /// <summary>
        /// <para>The list of results returned when the synchronous search is successful.</para>
        /// </summary>
        [NameInMap("SearchResult")]
        [Validation(Required=false)]
        public List<WebSearchResponseBodySearchResult> SearchResult { get; set; }
        public class WebSearchResponseBodySearchResult : TeaModel {
            /// <summary>
            /// <para>The original URL of the result on the search engine result page, which retains the address before redirection. This parameter is returned when IncludeOriginalUrl is set to true and the search engine provides the URL.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://www.baidu.com/link?url=example">https://www.baidu.com/link?url=example</a></para>
            /// </summary>
            [NameInMap("OriginalUrl")]
            [Validation(Required=false)]
            public string OriginalUrl { get; set; }

            /// <summary>
            /// <para>The search engine from which the result is retrieved.</para>
            /// 
            /// <b>Example:</b>
            /// <para>baidu</para>
            /// </summary>
            [NameInMap("SearchEngine")]
            [Validation(Required=false)]
            public string SearchEngine { get; set; }

            /// <summary>
            /// <para>The URL of the search engine result page that contains the result.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://www.baidu.com/s?wd=DTS">https://www.baidu.com/s?wd=DTS</a></para>
            /// </summary>
            [NameInMap("SearchEngineUrl")]
            [Validation(Required=false)]
            public string SearchEngineUrl { get; set; }

            /// <summary>
            /// <para>The summary of the web page content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Spring Boot makes it easy to create stand-alone, production-grade Spring based Applications.</para>
            /// </summary>
            [NameInMap("Snippet")]
            [Validation(Required=false)]
            public string Snippet { get; set; }

            /// <summary>
            /// <para>The title of the web page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Spring Boot</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

            /// <summary>
            /// <para>The URL of the web page.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://xxx/projects/spring-boot">https://xxx/projects/spring-boot</a></para>
            /// </summary>
            [NameInMap("Url")]
            [Validation(Required=false)]
            public string Url { get; set; }

        }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of actual results returned when the synchronous search is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TotalResults")]
        [Validation(Required=false)]
        public int? TotalResults { get; set; }

    }

}
