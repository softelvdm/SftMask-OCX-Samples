/****************************************************************************/
/* SftMask/OCX 8.0 - ActiveX Masked Edit Control                            */
/* Copyright (C) 1998, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/
#pragma once

// A list view that follows Windows' dark mode.
class CDarkList : public CListCtrl
{
public:
    void ApplyColors()
    {
        BOOL fDark = SftDarkMode_IsActive();
        COLORREF back = fDark ? SFTDARKMODE_BG_COLOR : GetSysColor(COLOR_WINDOW);
        SetBkColor(back);
        SetTextBkColor(back);
        SetTextColor(fDark ? SFTDARKMODE_TEXT_COLOR : GetSysColor(COLOR_WINDOWTEXT));
        SetWindowTheme(m_hWnd, fDark ? L"DarkMode_ItemsView" : L"Explorer", NULL);
        SetWindowTheme(GetHeaderCtrl()->m_hWnd, fDark ? L"DarkMode_ItemsView" : NULL, NULL);
        Invalidate();
    }

protected:
    // The dark header keeps its dark text, so the text color is set when the header is drawn.
    virtual BOOL OnNotify(WPARAM wParam, LPARAM lParam, LRESULT* pResult)
    {
        LPNMCUSTOMDRAW lpDraw = (LPNMCUSTOMDRAW) lParam;
        if (lpDraw->hdr.code == NM_CUSTOMDRAW && SftDarkMode_IsActive()) {
            if (lpDraw->dwDrawStage == CDDS_PREPAINT) {
                *pResult = CDRF_NOTIFYITEMDRAW;
                return TRUE;
            }
            if (lpDraw->dwDrawStage == CDDS_ITEMPREPAINT)
                ::SetTextColor(lpDraw->hdc, SFTDARKMODE_TEXT_COLOR);
        }
        return CListCtrl::OnNotify(wParam, lParam, pResult);
    }
};
